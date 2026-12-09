using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LeisaiMotion1.Motion;

namespace LeisaiMotion1.Forms
{
    public partial class MainForm : Form
    {
        private readonly Timer _refreshTimer = new Timer();
        private IMotionCard _card;
        private AxisConfig[] _axes;
        private int _axisIndex;
        private bool _jogging;
        private bool _estopLatched;
        private CheckBox[] _inBits;
        private CheckBox[] _outBits;
        private bool _suppressOutEvent;
        private bool _initializing = true;
        /// <summary>连接成功后的状态栏文字，急停/复位后要还原它。</summary>
        private string _cardInfo = "未连接";

        public MainForm()
        {
            InitializeComponent();

            MotionSettings.Load();
            _axes = MotionSettings.Axes;

            BuildIoPanel();
            // 控件事件统一在 MainForm.Designer.cs 的 InitializeComponent 里绑定，设计器双击可见

            _refreshTimer.Interval = 200;          // 200ms 刷新一次状态，够用又不占 CPU
            _refreshTimer.Tick += RefreshTimer_Tick;

            chkSim.Checked = true;                 // 默认仿真，先把界面跑起来
            numSpeed.Value = Clamp((decimal)MotionSettings.JogVelocity, numSpeed.Minimum, numSpeed.Maximum);

            FillAxisCombo();
            SetConnected(false);

            _initializing = false;
            Log("程序启动完成。当前为【仿真模式】，点【初始化连接】即可离线试跑全部功能。");
        }

        // ============================================================
        // 初始化
        // ============================================================

        private void FillAxisCombo()
        {
            cboAxis.Items.Clear();
            int count = MotionSettings.AxisCount;
            for (int i = 0; i < count; i++)
                cboAxis.Items.Add("轴" + i + "  (Axis " + i + ")");
            cboAxis.SelectedIndex = 0;
            lblAxisHint.Text = "共 " + count + " 轴（0~" + (count - 1) + "）";
        }

        private void BuildIoPanel()
        {
            // IO 点位多，运行时生成，避免设计器里堆 32 个控件
            _inBits = new CheckBox[16];
            _outBits = new CheckBox[16];

            for (int i = 0; i < 16; i++)
            {
                var input = new CheckBox();
                input.Text = "IN" + i;
                input.Location = new Point(88 + i * 62, 20);
                input.Size = new Size(60, 22);
                input.AutoCheck = false;          // 只显示，不允许点
                input.TabStop = false;
                gbIO.Controls.Add(input);
                _inBits[i] = input;

                var output = new CheckBox();
                output.Text = "OUT" + i;
                output.Location = new Point(88 + i * 62, 62);
                output.Size = new Size(60, 24);
                output.Appearance = Appearance.Button;   // 按钮样式，点一下翻转
                output.TextAlign = ContentAlignment.MiddleCenter;
                output.Tag = i;
                output.CheckedChanged += OutBit_CheckedChanged;
                gbIO.Controls.Add(output);
                _outBits[i] = output;
            }
        }

        private void WireEvents()
        {
            // 已废弃：所有控件事件已移到 MainForm.Designer.cs 的 InitializeComponent 中绑定，
            // 目的是让 Visual Studio 设计器能识别事件（双击控件直接跳到方法）。
        }

        private void chkSim_CheckedChanged(object sender, EventArgs e)
        {
            if (_initializing) return;
            Log(chkSim.Checked
                ? "已切到【仿真模式】：下次初始化连接使用仿真卡，不会真正驱动电机。"
                : "已切到【真卡模式】：下次初始化连接会加载 LTDMC.dll 连接 DMC3800。");
        }

        // ============================================================
        // 连接 / 复位
        // ============================================================

        private void btnInit_Click(object sender, EventArgs e)
        {
            if (_card != null && _card.IsOpen)
            {
                Log("板卡已连接，无需重复初始化。");
                return;
            }

            IMotionCard card = chkSim.Checked
                ? (IMotionCard)new SimulatedCard(MotionSettings.AxisCount)
                : new Dmc3800Card();

            string message;
            if (!card.Open(out message))
            {
                Log("[失败] " + message);
                MessageBox.Show(message, "初始化失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _card = card;
            Log("[成功] " + message);

            // 初始化后必须把每个轴的参数下发一遍，否则速度曲线/当量都是卡内默认值
            int count = Math.Min(_card.AxisCount, _axes.Length);
            for (int i = 0; i < count; i++)
            {
                try
                {
                    _card.ApplyAxisConfig(_axes[i]);
                }
                catch (Exception ex)
                {
                    Log("[警告] 轴" + i + " 参数下发失败：" + ex.Message);
                }
            }

            _cardInfo = "已连接：" + _card.Name + "，轴数 " + _card.AxisCount + "，参数已下发";
            lblCard.Text = _cardInfo;
            lblCard.ForeColor = Color.SeaGreen;

            _estopLatched = false;
            SetConnected(true);
            _refreshTimer.Start();
            RefreshTimer_Tick(null, EventArgs.Empty);
        }

        private void btnCloseCard_Click(object sender, EventArgs e)
        {
            _refreshTimer.Stop();
            if (_card != null)
            {
                _card.Close();
                Log("已断开板卡连接。");
            }
            _card = null;
            _estopLatched = false;
            _cardInfo = "未连接";
            lblCard.Text = "未连接";
            lblCard.ForeColor = Color.DimGray;
            SetConnected(false);
            ClearStatusLabels();
        }

        private void btnResetCard_Click(object sender, EventArgs e)
        {
            // 板卡复位属于"恢复类"操作，急停锁定期间也允许执行
            if (!IsCardReady()) return;
            try
            {
                Log("板卡复位中……（关板 -> 重新初始化 -> 重发参数）");
                _card.ResetCard();
                Log("[成功] 板卡复位完成，轴参数已重新下发。");
            }
            catch (Exception ex)
            {
                Log("[失败] 板卡复位异常：" + ex.Message);
                MessageBox.Show(ex.Message, "板卡复位失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmgReset_Click(object sender, EventArgs e)
        {
            // 注意：这里只能用 IsCardReady()，不能用 EnsureReady()。
            // EnsureReady 会拦"急停未复位"的状态，而复位按钮本身就在解除这个状态，否则永远复位不了。
            if (!IsCardReady()) return;

            int count = Math.Min(_card.AxisCount, _axes.Length);
            var errors = new System.Text.StringBuilder();

            for (int i = 0; i < count; i++)
            {
                // 每个轴单独 try：一个轴失败不影响其它轴复位
                try { _card.EStop(i); }
                catch (Exception ex) { errors.AppendLine("轴" + i + " 停止失败：" + ex.Message); }

                try { _card.ClearAlarm(i); }
                catch (Exception ex)
                {
                    errors.AppendLine("轴" + i + " 清报警失败：" + ex.Message);
                    // 清报警失败时兜底：至少把使能重新拉起来，避免整机卡死在断使能
                    try { _card.SetServoOn(i, true); } catch (Exception) { }
                }
            }

            _estopLatched = false;
            SetMotionCommandEnabled(true);
            lblCard.Text = _cardInfo;
            lblCard.ForeColor = Color.SeaGreen;
            Log("[成功] 急停复位完成：全部轴已停止、报警已清、伺服已重新使能。");
            RefreshTimer_Tick(null, EventArgs.Empty);

            if (errors.Length > 0)
            {
                string detail = errors.ToString();
                Log("[警告] 急停复位过程中存在异常：" + Environment.NewLine + detail);
                MessageBox.Show("部分轴复位未完全成功，请检查驱动器和接线：" + Environment.NewLine + Environment.NewLine + detail,
                    "急停复位警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ============================================================
        // 轴选择 / 参数
        // ============================================================

        private void cboAxis_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboAxis.SelectedIndex < 0) return;
            _axisIndex = cboAxis.SelectedIndex;
            LoadAxisToControls(_axes[_axisIndex]);
            if (!_initializing) Log("切换控制轴：轴" + _axisIndex);
        }

        private void LoadAxisToControls(AxisConfig cfg)
        {
            numEquiv.Value = Clamp((decimal)cfg.Equiv, numEquiv.Minimum, numEquiv.Maximum);
            numMaxVel.Value = Clamp((decimal)cfg.MaxVel, numMaxVel.Minimum, numMaxVel.Maximum);
            numAcc.Value = Clamp((decimal)cfg.AccTime, numAcc.Minimum, numAcc.Maximum);
            numDec.Value = Clamp((decimal)cfg.DecTime, numDec.Minimum, numDec.Maximum);
            numSoftNeg.Value = Clamp((decimal)cfg.SoftLimitNeg, numSoftNeg.Minimum, numSoftNeg.Maximum);
            numSoftPos.Value = Clamp((decimal)cfg.SoftLimitPos, numSoftPos.Minimum, numSoftPos.Maximum);
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            AxisConfig cfg = _axes[_axisIndex];
            cfg.Equiv = (double)numEquiv.Value;
            cfg.MaxVel = (double)numMaxVel.Value;
            cfg.AccTime = (double)numAcc.Value;
            cfg.DecTime = (double)numDec.Value;
            cfg.SoftLimitNeg = (double)numSoftNeg.Value;
            cfg.SoftLimitPos = (double)numSoftPos.Value;
            cfg.SoftLimitEnable = cfg.SoftLimitNeg < cfg.SoftLimitPos;

            if (!EnsureReady()) return;
            try
            {
                _card.ApplyAxisConfig(cfg);
                Log("[成功] 轴" + _axisIndex + " 参数已下发：" + cfg);
            }
            catch (Exception ex)
            {
                Log("[失败] 下发参数异常：" + ex.Message);
            }
        }

        private void btnServoOn_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;
            try
            {
                _card.SetServoOn(_axisIndex, true);
                Log("轴" + _axisIndex + " 伺服使能。");
            }
            catch (Exception ex)
            {
                Log("[失败] 伺服使能异常：" + ex.Message);
            }
        }

        private void btnServoOff_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;
            try
            {
                _card.Stop(_axisIndex);
                _card.SetServoOn(_axisIndex, false);
                Log("轴" + _axisIndex + " 已停止并断使能。");
            }
            catch (Exception ex)
            {
                Log("[失败] 断使能异常：" + ex.Message);
            }
        }

        // ============================================================
        // 运动
        // ============================================================

        private void btnJogNeg_MouseDown(object sender, MouseEventArgs e) { StartJog(-1); }
        private void btnJogPos_MouseDown(object sender, MouseEventArgs e) { StartJog(1); }

        private void StartJog(int direction)
        {
            if (!EnsureReady()) return;
            try
            {
                _card.JogStart(_axisIndex, direction, (double)numSpeed.Value);
                _jogging = true;
                Log("轴" + _axisIndex + " 点动 " + (direction > 0 ? "正向" : "负向")
                    + "，速度 " + numSpeed.Value.ToString("F3", CultureInfo.InvariantCulture) + " 单位/s");
            }
            catch (Exception ex)
            {
                Log("[失败] 点动异常：" + ex.Message);
            }
        }

        private void btnJog_MouseUp(object sender, MouseEventArgs e) { StopJog("松开按钮"); }
        private void btnJog_MouseLeave(object sender, EventArgs e) { StopJog("鼠标移出"); }

        private void StopJog(string reason)
        {
            if (!_jogging || _card == null) return;
            _jogging = false;
            try
            {
                _card.Stop(_axisIndex);
                Log("轴" + _axisIndex + " 停止点动（" + reason + "）。");
            }
            catch (Exception ex)
            {
                Log("[失败] 停止点动异常：" + ex.Message);
            }
        }

        private void btnRelMove_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;
            try
            {
                double dist = (double)numRel.Value;
                _card.MoveRel(_axisIndex, dist, (double)numSpeed.Value);
                Log("轴" + _axisIndex + " 相对移动 " + dist.ToString("F3", CultureInfo.InvariantCulture) + " 单位。");
            }
            catch (Exception ex)
            {
                Log("[失败] 相对移动异常：" + ex.Message);
            }
        }

        private void btnAbsMove_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;
            try
            {
                double pos = (double)numAbs.Value;
                _card.MoveAbs(_axisIndex, pos, (double)numSpeed.Value);
                Log("轴" + _axisIndex + " 绝对定位到 " + pos.ToString("F3", CultureInfo.InvariantCulture) + " 单位。");
            }
            catch (Exception ex)
            {
                Log("[失败] 绝对定位异常：" + ex.Message);
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;
            try
            {
                AxisConfig cfg = _axes[_axisIndex];
                _card.Home(_axisIndex, cfg);
                Log("轴" + _axisIndex + " 开始回零（方向 " + (cfg.HomeDir == 0 ? "正向" : "负向")
                    + "，速度 " + cfg.HomeVel.ToString("F3", CultureInfo.InvariantCulture) + " 单位/s）。");
            }
            catch (Exception ex)
            {
                Log("[失败] 回零异常：" + ex.Message);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!EnsureReady()) return;
            try
            {
                _card.Stop(_axisIndex);
                Log("轴" + _axisIndex + " 已停止（减速停）。");
            }
            catch (Exception ex)
            {
                Log("[失败] 停止异常：" + ex.Message);
            }
        }

        private void btnEStop_Click(object sender, EventArgs e)
        {
            if (_card == null || !_card.IsOpen)
            {
                Log("[提示] 未连接板卡，急停只按下了界面按钮。");
                return;
            }

            // 急停要"尽力而为"：任何一个轴抛异常都不影响其它轴停下
            int count = Math.Min(_card.AxisCount, _axes.Length);
            int failed = 0;
            for (int i = 0; i < count; i++)
            {
                try { _card.EStop(i); }
                catch (Exception) { failed++; }
            }

            _estopLatched = true;
            _jogging = false;
            SetMotionCommandEnabled(false);
            lblCard.Text = "⚠ 急停已触发，请排除故障后点【急停复位】";
            lblCard.ForeColor = Color.Firebrick;
            Log("[急停] " + DateTime.Now.ToString("HH:mm:ss.fff") + " 全部轴立即停止"
                + (failed > 0 ? "（" + failed + " 个轴调用异常）" : "")
                + "。请排除故障后点【急停复位】。");
        }

        // ============================================================
        // 状态刷新
        // ============================================================

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (_card == null || !_card.IsOpen) return;

            try
            {
                int axis = _axisIndex;

                lblPosValue.Text = _card.GetPosition(axis).ToString("F3");

                bool done = _card.IsDone(axis);
                lblRunValue.Text = done ? "到位 / 停止" : "运行中";
                lblRunValue.ForeColor = done ? Color.SeaGreen : Color.OrangeRed;

                SetState(lblServoValue, _card.GetServoOn(axis), "已使能", "未使能");
                SetState(lblAlmValue, !_card.GetAlarm(axis), "正常", "报警");
                SetState(lblInpValue, _card.GetInPosition(axis), "到位", "未到位");

                bool neg = _card.GetLimitNeg(axis);
                bool pos = _card.GetLimitPos(axis);
                lblLimValue.Text = (neg ? "负限位触发" : "负 OK") + "  /  " + (pos ? "正限位触发" : "正 OK");
                lblLimValue.ForeColor = (neg || pos) ? Color.Firebrick : Color.SeaGreen;

                SetState(lblOrgValue, _card.GetHomeSensor(axis), "已压原点", "未压原点");

                for (int i = 0; i < 16; i++)
                    _inBits[i].Checked = _card.ReadInBit(i);
            }
            catch (Exception ex)
            {
                _refreshTimer.Stop();
                Log("[刷新中断] " + ex.Message);
            }
        }

        private static void SetState(Label label, bool ok, string okText, string badText)
        {
            label.Text = ok ? okText : badText;
            label.ForeColor = ok ? Color.SeaGreen : Color.Firebrick;
        }

        private void ClearStatusLabels()
        {
            lblPosValue.Text = "0.000";
            lblRunValue.Text = "—";
            lblServoValue.Text = "—";
            lblAlmValue.Text = "—";
            lblInpValue.Text = "—";
            lblLimValue.Text = "—";
            lblOrgValue.Text = "—";
            foreach (Label lbl in new[] { lblRunValue, lblServoValue, lblAlmValue, lblInpValue, lblLimValue, lblOrgValue })
                lbl.ForeColor = Color.DimGray;
            foreach (CheckBox chk in _inBits) chk.Checked = false;
        }

        // ============================================================
        // IO
        // ============================================================

        private void OutBit_CheckedChanged(object sender, EventArgs e)
        {
            if (_suppressOutEvent) return;
            var chk = sender as CheckBox;
            if (chk == null) return;

            int bit = (int)chk.Tag;
            if (_card == null || !_card.IsOpen)
            {
                Log("[提示] 未连接板卡，OUT" + bit + " 只在界面上翻转。");
                return;
            }

            try
            {
                _card.WriteOutBit(bit, chk.Checked);
                Log("OUT" + bit + " -> " + (chk.Checked ? "ON" : "OFF"));
            }
            catch (Exception ex)
            {
                Log("[失败] 写输出 OUT" + bit + " 异常：" + ex.Message);
                _suppressOutEvent = true;
                chk.Checked = !chk.Checked;
                _suppressOutEvent = false;
            }
        }

        // ============================================================
        // 公共
        // ============================================================

        /// <summary>只判断"卡是否可用"，不看急停状态。急停复位、板卡复位这类"恢复类"操作要用它。</summary>
        private bool IsCardReady()
        {
            if (_card == null || !_card.IsOpen)
            {
                Log("[提示] 请先点【初始化连接】。");
                return false;
            }
            return true;
        }

        /// <summary>运动指令用：卡可用 + 不在急停锁定状态。</summary>
        private bool EnsureReady()
        {
            if (!IsCardReady()) return false;
            if (_estopLatched)
            {
                Log("[提示] 急停状态未复位，请先点【急停复位】。");
                return false;
            }
            return true;
        }

        private void SetConnected(bool connected)
        {
            btnInit.Enabled = !connected;
            btnCloseCard.Enabled = connected;
            btnResetCard.Enabled = connected;
            btnEmgReset.Enabled = connected;
            chkSim.Enabled = !connected;

            // 面板本身一直保持正常颜色，只按需禁用具体按钮，界面不会整块发灰
            btnApply.Enabled = connected;
            SetMotionCommandEnabled(connected);
        }

        /// <summary>只锁"会让轴动起来"的按钮，面板保持正常颜色，避免整块变灰看不清状态。</summary>
        private void SetMotionCommandEnabled(bool enabled)
        {
            btnJogNeg.Enabled = enabled;
            btnJogPos.Enabled = enabled;
            btnRelMove.Enabled = enabled;
            btnAbsMove.Enabled = enabled;
            btnHome.Enabled = enabled;
            btnStop.Enabled = enabled;
            btnServoOn.Enabled = enabled;
            btnServoOff.Enabled = enabled;
        }

        private void Log(string message)
        {
            txtLog.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + message + Environment.NewLine);
            if (txtLog.TextLength > 20000)                 // 防止日志无限增长卡界面
                txtLog.Text = txtLog.Text.Substring(txtLog.TextLength - 15000);
            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.ScrollToCaret();
        }

        private static decimal Clamp(decimal value, decimal min, decimal max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _refreshTimer.Stop();
            if (_card != null) _card.Close();
        }
    }
}