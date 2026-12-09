using System;
using System.Collections.Generic;
using LeisaiMotion1.Motion.Native;

namespace LeisaiMotion1.Motion
{
    /// <summary>
    /// 雷赛 DMC3800（DMC3000 系列，8 轴脉冲型 PCI 卡）实现。
    /// 所有对 LTDMC.dll 的调用都在这里，界面不直接碰原生函数。
    /// </summary>
    public sealed class Dmc3800Card : IMotionCard
    {
        /// <summary>DMC3800 是 8 轴卡。</summary>
        public const int MaxAxis = 8;

        /// <summary>轴状态字位定义（见手册 9.7 节"运动状态检测"）。若你的 SDK 版本不同，改这里即可。</summary>
        private const int BitAlarm = 0;   // 伺服报警
        private const int BitElPos = 1;   // 正限位
        private const int BitElNeg = 2;   // 负限位
        private const int BitOrg = 3;     // 原点
        private const int BitInp = 5;     // 到位
        private const int BitSevon = 6;   // 伺服使能

        private bool _opened;
        private bool _axisIoStatusSupported = true;
        private bool _ercSupported = true;

        /// <summary>最后一次下发的轴参数，板卡复位后用它重新配置。</summary>
        private readonly Dictionary<int, AxisConfig> _applied = new Dictionary<int, AxisConfig>();

        public string Name { get { return "DMC3800"; } }
        public bool IsOpen { get { return _opened; } }
        public int AxisCount { get { return MaxAxis; } }

        public bool Open(out string message)
        {
            try
            {
                ushort cards = Ltdmc.dmc_board_init();
                if (cards == 0 || cards == 0xFFFF)
                {
                    _opened = false;
                    message = "未检测到控制卡（dmc_board_init 返回 " + cards + "）。请依次确认："
                            + "① PCI 卡已插好在主板插槽；② 雷赛驱动已安装（设备管理器里能看到 DMC3800）；"
                            + "③ 程序以管理员身份运行；④ 生成的 exe 是 x86 版本。";
                    return false;
                }

                _opened = true;
                message = "板卡初始化成功，检测到 " + cards + " 张卡。";
                return true;
            }
            catch (DllNotFoundException)
            {
                _opened = false;
                message = "找不到 LTDMC.dll。把雷赛 SDK 里的 LTDMC.dll 复制到 exe 同目录，"
                        + "或安装雷赛驱动（安装后 DLL 会注册到系统）。";
                return false;
            }
            catch (BadImageFormatException)
            {
                _opened = false;
                message = "LTDMC.dll 位数与程序不匹配。请确认工程平台是 x86（雷赛 DLL 多为 32 位）。";
                return false;
            }
            catch (EntryPointNotFoundException ex)
            {
                _opened = false;
                message = "LTDMC.dll 中找不到函数：" + ex.Message + "。说明 SDK 版本与此封装不一致，去 Native/Ltdmc.cs 里核对函数名。";
                return false;
            }
        }

        public void Close()
        {
            if (!_opened) return;
            try { Ltdmc.dmc_board_close(); }
            catch (Exception) { /* 关闭阶段吞掉异常，避免退出时弹框 */ }
            _opened = false;
            _applied.Clear();
        }

        public void ResetCard()
        {
            EnsureOpen();
            Ltdmc.dmc_board_close();
            _opened = false;

            ushort cards = Ltdmc.dmc_board_init();
            if (cards == 0 || cards == 0xFFFF)
                throw new MotionException("dmc_board_init", cards, "板卡复位后仍未检测到控制卡。");

            _opened = true;

            // 复位后卡内参数全部恢复默认，必须重新下发
            foreach (KeyValuePair<int, AxisConfig> kv in _applied)
                ApplyAxisCore(kv.Value);
        }

        public void ApplyAxisConfig(AxisConfig cfg)
        {
            EnsureOpen();
            ApplyAxisCore(cfg);
            _applied[cfg.AxisIndex] = cfg;
        }

        private void ApplyAxisCore(AxisConfig cfg)
        {
            ushort axis = (ushort)cfg.AxisIndex;

            Check(Ltdmc.dmc_set_pulse_outmode(axis, 0), "dmc_set_pulse_outmode");   // 脉冲+方向，正逻辑
            Check(Ltdmc.dmc_set_equiv(axis, cfg.Equiv), "dmc_set_equiv");
            Check(Ltdmc.dmc_set_profile_unit(axis, 0, cfg.MaxVel, cfg.AccTime, cfg.DecTime), "dmc_set_profile_unit");
            Check(Ltdmc.dmc_set_s_profile(axis, 0, 0), "dmc_set_s_profile");        // 梯形曲线

            ushort limitEnable = (ushort)(cfg.SoftLimitEnable ? 1 : 0);
            int pos = (int)Math.Round(cfg.SoftLimitPos * cfg.Equiv);
            int neg = (int)Math.Round(cfg.SoftLimitNeg * cfg.Equiv);
            Check(Ltdmc.dmc_set_softlimit(axis, limitEnable, 0, pos, neg), "dmc_set_softlimit");
        }

        // ================= 伺服 =================

        public void SetServoOn(int axis, bool on)
        {
            EnsureOpen();
            Check(Ltdmc.dmc_set_sevon_enable((ushort)axis, (ushort)(on ? 1 : 0)), "dmc_set_sevon_enable");
        }

        public bool GetServoOn(int axis)
        {
            return GetBit(axis, BitSevon);
        }

        public bool GetAlarm(int axis)
        {
            return GetBit(axis, BitAlarm);
        }

        public bool GetInPosition(int axis)
        {
            // 有 INP 信号就读 INP，读不到时退化成"运动是否结束"
            if (_axisIoStatusSupported) return GetBit(axis, BitInp);
            return IsDone(axis);
        }

        public bool GetLimitPos(int axis)
        {
            return GetBit(axis, BitElPos);
        }

        public bool GetLimitNeg(int axis)
        {
            return GetBit(axis, BitElNeg);
        }

        public bool GetHomeSensor(int axis)
        {
            return GetBit(axis, BitOrg);
        }

        private bool GetBit(int axis, int bit)
        {
            ushort status = ReadAxisIoStatus(axis);
            return ((status >> bit) & 0x01) == 1;
        }

        private ushort ReadAxisIoStatus(int axis)
        {
            if (!_axisIoStatusSupported) return 0;
            try
            {
                ushort status;
                ushort ret = Ltdmc.dmc_axis_io_status((ushort)axis, out status);
                return ret == 0 ? status : (ushort)0;
            }
            catch (EntryPointNotFoundException)
            {
                // SDK 版本没有这个函数：降级运行，界面上的状态灯全部按"无信号"显示
                _axisIoStatusSupported = false;
                return 0;
            }
        }

        // ================= 运动 =================

        public double GetPosition(int axis)
        {
            EnsureOpen();
            return Ltdmc.dmc_get_position_unit((ushort)axis);
        }

        public bool IsDone(int axis)
        {
            EnsureOpen();
            return Ltdmc.dmc_check_done((ushort)axis) != 0;
        }

        public void MoveAbs(int axis, double position, double velocity)
        {
            EnsureOpen();
            SetSpeed(axis, velocity);
            Check(Ltdmc.dmc_pmove_unit((ushort)axis, position, 1), "dmc_pmove_unit(绝对)");
        }

        public void MoveRel(int axis, double distance, double velocity)
        {
            EnsureOpen();
            SetSpeed(axis, velocity);
            Check(Ltdmc.dmc_pmove_unit((ushort)axis, distance, 0), "dmc_pmove_unit(相对)");
        }

        public void JogStart(int axis, int direction, double velocity)
        {
            EnsureOpen();
            SetSpeed(axis, velocity);
            ushort dir = (ushort)(direction >= 0 ? 1 : 0);   // 0 负向，1 正向
            Check(Ltdmc.dmc_vmove((ushort)axis, dir), "dmc_vmove");
        }

        public void Stop(int axis)
        {
            EnsureOpen();
            Check(Ltdmc.dmc_stop((ushort)axis, 0), "dmc_stop(减速停)");
        }

        public void EStop(int axis)
        {
            // 急停要保证一定发出去，即使板卡状态异常也不允许抛异常打断循环
            if (!_opened) return;
            try { Ltdmc.dmc_stop((ushort)axis, 1); }
            catch (Exception) { }
        }

        /// <summary>运动前临时改速度：用当前轴的加减速时间重设速度曲线。</summary>
        private void SetSpeed(int axis, double velocity)
        {
            AxisConfig cfg;
            if (!_applied.TryGetValue(axis, out cfg))
                cfg = new AxisConfig { AxisIndex = axis };

            if (velocity <= 0) velocity = cfg.MaxVel;
            if (velocity > cfg.MaxVel) velocity = cfg.MaxVel;

            Check(Ltdmc.dmc_set_profile_unit((ushort)axis, 0, velocity, cfg.AccTime, cfg.DecTime), "dmc_set_profile_unit");
        }

        // ================= 回零 =================

        public void Home(int axis, AxisConfig cfg)
        {
            EnsureOpen();

            ushort homeDir = (ushort)(cfg.HomeDir == 0 ? 0 : 1);
            ushort velMode = 0;                       // 低速回零，现场最稳
            ushort homeMode = (ushort)cfg.HomeMode;
            double escapeStep = cfg.HomeOffset * cfg.Equiv;   // 偏移量按脉冲给

            Check(Ltdmc.dmc_set_homemode((ushort)axis, homeDir, velMode, cfg.HomeVel, homeMode, escapeStep), "dmc_set_homemode");
            Check(Ltdmc.dmc_home_move((ushort)axis), "dmc_home_move");
        }

        public bool GetHomeResult(int axis)
        {
            EnsureOpen();
            return Ltdmc.dmc_get_home_result((ushort)axis) != 0;
        }

        // ================= 报警 =================

        public void ClearAlarm(int axis)
        {
            EnsureOpen();

            Stop(axis);
            SetServoOn(axis, false);

            // 给驱动器一个 ERC 脉冲（20ms），告诉它清报警
            if (_ercSupported)
            {
                try
                {
                    Check(Ltdmc.dmc_write_erc((ushort)axis, 1), "dmc_write_erc");
                    System.Threading.Thread.Sleep(20);
                    Check(Ltdmc.dmc_write_erc((ushort)axis, 0), "dmc_write_erc");
                }
                catch (EntryPointNotFoundException)
                {
                    _ercSupported = false;   // 该 SDK 没有 ERC 函数，跳过
                }
            }

            SetServoOn(axis, true);
        }

        // ================= IO =================

        public bool ReadInBit(int bit)
        {
            if (!_opened) return false;
            try { return Ltdmc.dmc_read_inbit(0, (ushort)bit) != 0; }
            catch (Exception) { return false; }
        }

        public void WriteOutBit(int bit, bool value)
        {
            EnsureOpen();
            Check(Ltdmc.dmc_write_outbit(0, (ushort)bit, (ushort)(value ? 1 : 0)), "dmc_write_outbit");
        }

        // ================= 内部 =================

        private void EnsureOpen()
        {
            if (!_opened) throw new MotionException("board", -1, "板卡未初始化，请先点【初始化连接】。");
        }

        private static void Check(ushort ret, string function)
        {
            if (ret != 0)
                throw new MotionException(function, ret, function + " 调用失败，返回码 " + ret + "（含义见手册附录错误码表）。");
        }
    }
}