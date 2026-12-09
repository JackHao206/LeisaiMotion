namespace LeisaiMotion1.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gbConn = new System.Windows.Forms.GroupBox();
            this.btnInit = new System.Windows.Forms.Button();
            this.btnCloseCard = new System.Windows.Forms.Button();
            this.btnResetCard = new System.Windows.Forms.Button();
            this.btnEmgReset = new System.Windows.Forms.Button();
            this.chkSim = new System.Windows.Forms.CheckBox();
            this.lblCard = new System.Windows.Forms.Label();
            this.gbAxis = new System.Windows.Forms.GroupBox();
            this.lblAxisCap = new System.Windows.Forms.Label();
            this.cboAxis = new System.Windows.Forms.ComboBox();
            this.lblAxisHint = new System.Windows.Forms.Label();
            this.lblEquivCap = new System.Windows.Forms.Label();
            this.numEquiv = new System.Windows.Forms.NumericUpDown();
            this.lblMaxVelCap = new System.Windows.Forms.Label();
            this.numMaxVel = new System.Windows.Forms.NumericUpDown();
            this.lblAccCap = new System.Windows.Forms.Label();
            this.numAcc = new System.Windows.Forms.NumericUpDown();
            this.lblDecCap = new System.Windows.Forms.Label();
            this.numDec = new System.Windows.Forms.NumericUpDown();
            this.lblSoftNegCap = new System.Windows.Forms.Label();
            this.numSoftNeg = new System.Windows.Forms.NumericUpDown();
            this.lblSoftPosCap = new System.Windows.Forms.Label();
            this.numSoftPos = new System.Windows.Forms.NumericUpDown();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnServoOn = new System.Windows.Forms.Button();
            this.btnServoOff = new System.Windows.Forms.Button();
            this.gbStatus = new System.Windows.Forms.GroupBox();
            this.lblPosCap = new System.Windows.Forms.Label();
            this.lblPosValue = new System.Windows.Forms.Label();
            this.lblRunCap = new System.Windows.Forms.Label();
            this.lblRunValue = new System.Windows.Forms.Label();
            this.lblServoCap = new System.Windows.Forms.Label();
            this.lblServoValue = new System.Windows.Forms.Label();
            this.lblAlmCap = new System.Windows.Forms.Label();
            this.lblAlmValue = new System.Windows.Forms.Label();
            this.lblInpCap = new System.Windows.Forms.Label();
            this.lblInpValue = new System.Windows.Forms.Label();
            this.lblLimCap = new System.Windows.Forms.Label();
            this.lblLimValue = new System.Windows.Forms.Label();
            this.lblOrgCap = new System.Windows.Forms.Label();
            this.lblOrgValue = new System.Windows.Forms.Label();
            this.lblStatusHint = new System.Windows.Forms.Label();
            this.gbMotion = new System.Windows.Forms.GroupBox();
            this.lblSpdCap = new System.Windows.Forms.Label();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
            this.btnJogNeg = new System.Windows.Forms.Button();
            this.btnJogPos = new System.Windows.Forms.Button();
            this.lblRelCap = new System.Windows.Forms.Label();
            this.numRel = new System.Windows.Forms.NumericUpDown();
            this.btnRelMove = new System.Windows.Forms.Button();
            this.lblAbsCap = new System.Windows.Forms.Label();
            this.numAbs = new System.Windows.Forms.NumericUpDown();
            this.btnAbsMove = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnEStop = new System.Windows.Forms.Button();
            this.lblMotionHint = new System.Windows.Forms.Label();
            this.gbIO = new System.Windows.Forms.GroupBox();
            this.lblInCap = new System.Windows.Forms.Label();
            this.lblOutCap = new System.Windows.Forms.Label();
            this.lblIoHint = new System.Windows.Forms.Label();
            this.gbLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.gbConn.SuspendLayout();
            this.gbAxis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEquiv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxVel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAcc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDec)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoftNeg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoftPos)).BeginInit();
            this.gbStatus.SuspendLayout();
            this.gbMotion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAbs)).BeginInit();
            this.gbIO.SuspendLayout();
            this.gbLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbConn
            // 
            this.gbConn.Controls.Add(this.btnInit);
            this.gbConn.Controls.Add(this.btnCloseCard);
            this.gbConn.Controls.Add(this.btnResetCard);
            this.gbConn.Controls.Add(this.btnEmgReset);
            this.gbConn.Controls.Add(this.chkSim);
            this.gbConn.Controls.Add(this.lblCard);
            this.gbConn.Location = new System.Drawing.Point(8, 6);
            this.gbConn.Name = "gbConn";
            this.gbConn.Size = new System.Drawing.Size(1092, 60);
            this.gbConn.TabIndex = 0;
            this.gbConn.TabStop = false;
            this.gbConn.Text = "① 连接与板卡";
            // 
            // btnInit
            // 
            this.btnInit.Location = new System.Drawing.Point(12, 22);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(110, 30);
            this.btnInit.TabIndex = 0;
            this.btnInit.Text = "初始化连接";
            this.btnInit.UseVisualStyleBackColor = true;
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
            // 
            // btnCloseCard
            // 
            this.btnCloseCard.Location = new System.Drawing.Point(130, 22);
            this.btnCloseCard.Name = "btnCloseCard";
            this.btnCloseCard.Size = new System.Drawing.Size(80, 30);
            this.btnCloseCard.TabIndex = 1;
            this.btnCloseCard.Text = "断开";
            this.btnCloseCard.UseVisualStyleBackColor = true;
            this.btnCloseCard.Click += new System.EventHandler(this.btnCloseCard_Click);
            // 
            // btnResetCard
            // 
            this.btnResetCard.Location = new System.Drawing.Point(218, 22);
            this.btnResetCard.Name = "btnResetCard";
            this.btnResetCard.Size = new System.Drawing.Size(92, 30);
            this.btnResetCard.TabIndex = 2;
            this.btnResetCard.Text = "板卡复位";
            this.btnResetCard.UseVisualStyleBackColor = true;
            this.btnResetCard.Click += new System.EventHandler(this.btnResetCard_Click);
            // 
            // btnEmgReset
            // 
            this.btnEmgReset.Location = new System.Drawing.Point(318, 22);
            this.btnEmgReset.Name = "btnEmgReset";
            this.btnEmgReset.Size = new System.Drawing.Size(96, 30);
            this.btnEmgReset.TabIndex = 3;
            this.btnEmgReset.Text = "急停复位";
            this.btnEmgReset.UseVisualStyleBackColor = true;
            this.btnEmgReset.Click += new System.EventHandler(this.btnEmgReset_Click);
            // 
            // chkSim
            // 
            this.chkSim.AutoSize = true;
            this.chkSim.Location = new System.Drawing.Point(428, 28);
            this.chkSim.Name = "chkSim";
            this.chkSim.Size = new System.Drawing.Size(198, 28);
            this.chkSim.TabIndex = 4;
            this.chkSim.Text = "仿真模式（无硬件）";
            this.chkSim.UseVisualStyleBackColor = true;
            this.chkSim.CheckedChanged += new System.EventHandler(this.chkSim_CheckedChanged);
            // 
            // lblCard
            // 
            this.lblCard.ForeColor = System.Drawing.Color.DimGray;
            this.lblCard.Location = new System.Drawing.Point(580, 28);
            this.lblCard.Name = "lblCard";
            this.lblCard.Size = new System.Drawing.Size(500, 20);
            this.lblCard.TabIndex = 5;
            this.lblCard.Text = "未连接";
            this.lblCard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gbAxis
            // 
            this.gbAxis.Controls.Add(this.lblAxisCap);
            this.gbAxis.Controls.Add(this.cboAxis);
            this.gbAxis.Controls.Add(this.lblAxisHint);
            this.gbAxis.Controls.Add(this.lblEquivCap);
            this.gbAxis.Controls.Add(this.numEquiv);
            this.gbAxis.Controls.Add(this.lblMaxVelCap);
            this.gbAxis.Controls.Add(this.numMaxVel);
            this.gbAxis.Controls.Add(this.lblAccCap);
            this.gbAxis.Controls.Add(this.numAcc);
            this.gbAxis.Controls.Add(this.lblDecCap);
            this.gbAxis.Controls.Add(this.numDec);
            this.gbAxis.Controls.Add(this.lblSoftNegCap);
            this.gbAxis.Controls.Add(this.numSoftNeg);
            this.gbAxis.Controls.Add(this.lblSoftPosCap);
            this.gbAxis.Controls.Add(this.numSoftPos);
            this.gbAxis.Controls.Add(this.btnApply);
            this.gbAxis.Controls.Add(this.btnServoOn);
            this.gbAxis.Controls.Add(this.btnServoOff);
            this.gbAxis.Location = new System.Drawing.Point(8, 72);
            this.gbAxis.Name = "gbAxis";
            this.gbAxis.Size = new System.Drawing.Size(350, 306);
            this.gbAxis.TabIndex = 1;
            this.gbAxis.TabStop = false;
            this.gbAxis.Text = "② 轴参数";
            // 
            // lblAxisCap
            // 
            this.lblAxisCap.Location = new System.Drawing.Point(10, 26);
            this.lblAxisCap.Name = "lblAxisCap";
            this.lblAxisCap.Size = new System.Drawing.Size(60, 20);
            this.lblAxisCap.TabIndex = 0;
            this.lblAxisCap.Text = "控制轴";
            this.lblAxisCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboAxis
            // 
            this.cboAxis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAxis.FormattingEnabled = true;
            this.cboAxis.Location = new System.Drawing.Point(80, 23);
            this.cboAxis.Name = "cboAxis";
            this.cboAxis.Size = new System.Drawing.Size(90, 32);
            this.cboAxis.TabIndex = 1;
            this.cboAxis.SelectedIndexChanged += new System.EventHandler(this.cboAxis_SelectedIndexChanged);
            // 
            // lblAxisHint
            // 
            this.lblAxisHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblAxisHint.Location = new System.Drawing.Point(178, 26);
            this.lblAxisHint.Name = "lblAxisHint";
            this.lblAxisHint.Size = new System.Drawing.Size(160, 20);
            this.lblAxisHint.TabIndex = 2;
            this.lblAxisHint.Text = "共 8 轴（0~7）";
            this.lblAxisHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEquivCap
            // 
            this.lblEquivCap.Location = new System.Drawing.Point(10, 58);
            this.lblEquivCap.Name = "lblEquivCap";
            this.lblEquivCap.Size = new System.Drawing.Size(108, 20);
            this.lblEquivCap.TabIndex = 3;
            this.lblEquivCap.Text = "脉冲当量";
            this.lblEquivCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numEquiv
            // 
            this.numEquiv.Location = new System.Drawing.Point(124, 55);
            this.numEquiv.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numEquiv.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numEquiv.Name = "numEquiv";
            this.numEquiv.Size = new System.Drawing.Size(90, 31);
            this.numEquiv.TabIndex = 4;
            this.numEquiv.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numEquiv.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // lblMaxVelCap
            // 
            this.lblMaxVelCap.Location = new System.Drawing.Point(10, 90);
            this.lblMaxVelCap.Name = "lblMaxVelCap";
            this.lblMaxVelCap.Size = new System.Drawing.Size(108, 20);
            this.lblMaxVelCap.TabIndex = 5;
            this.lblMaxVelCap.Text = "最大速度";
            this.lblMaxVelCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numMaxVel
            // 
            this.numMaxVel.DecimalPlaces = 3;
            this.numMaxVel.Location = new System.Drawing.Point(124, 87);
            this.numMaxVel.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numMaxVel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numMaxVel.Name = "numMaxVel";
            this.numMaxVel.Size = new System.Drawing.Size(90, 31);
            this.numMaxVel.TabIndex = 6;
            this.numMaxVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numMaxVel.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblAccCap
            // 
            this.lblAccCap.Location = new System.Drawing.Point(10, 122);
            this.lblAccCap.Name = "lblAccCap";
            this.lblAccCap.Size = new System.Drawing.Size(108, 20);
            this.lblAccCap.TabIndex = 7;
            this.lblAccCap.Text = "加速时间 (s)";
            this.lblAccCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numAcc
            // 
            this.numAcc.DecimalPlaces = 3;
            this.numAcc.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numAcc.Location = new System.Drawing.Point(124, 119);
            this.numAcc.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numAcc.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numAcc.Name = "numAcc";
            this.numAcc.Size = new System.Drawing.Size(90, 31);
            this.numAcc.TabIndex = 8;
            this.numAcc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numAcc.Value = new decimal(new int[] {
            100,
            0,
            0,
            196608});
            // 
            // lblDecCap
            // 
            this.lblDecCap.Location = new System.Drawing.Point(10, 154);
            this.lblDecCap.Name = "lblDecCap";
            this.lblDecCap.Size = new System.Drawing.Size(108, 20);
            this.lblDecCap.TabIndex = 9;
            this.lblDecCap.Text = "减速时间 (s)";
            this.lblDecCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numDec
            // 
            this.numDec.DecimalPlaces = 3;
            this.numDec.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numDec.Location = new System.Drawing.Point(124, 151);
            this.numDec.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numDec.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numDec.Name = "numDec";
            this.numDec.Size = new System.Drawing.Size(90, 31);
            this.numDec.TabIndex = 10;
            this.numDec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numDec.Value = new decimal(new int[] {
            100,
            0,
            0,
            196608});
            // 
            // lblSoftNegCap
            // 
            this.lblSoftNegCap.Location = new System.Drawing.Point(10, 186);
            this.lblSoftNegCap.Name = "lblSoftNegCap";
            this.lblSoftNegCap.Size = new System.Drawing.Size(108, 20);
            this.lblSoftNegCap.TabIndex = 11;
            this.lblSoftNegCap.Text = "软限位负向";
            this.lblSoftNegCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numSoftNeg
            // 
            this.numSoftNeg.DecimalPlaces = 3;
            this.numSoftNeg.Location = new System.Drawing.Point(124, 183);
            this.numSoftNeg.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numSoftNeg.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numSoftNeg.Name = "numSoftNeg";
            this.numSoftNeg.Size = new System.Drawing.Size(90, 31);
            this.numSoftNeg.TabIndex = 12;
            this.numSoftNeg.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSoftNeg.Value = new decimal(new int[] {
            100,
            0,
            0,
            -2147483648});
            // 
            // lblSoftPosCap
            // 
            this.lblSoftPosCap.Location = new System.Drawing.Point(10, 218);
            this.lblSoftPosCap.Name = "lblSoftPosCap";
            this.lblSoftPosCap.Size = new System.Drawing.Size(108, 20);
            this.lblSoftPosCap.TabIndex = 13;
            this.lblSoftPosCap.Text = "软限位正向";
            this.lblSoftPosCap.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numSoftPos
            // 
            this.numSoftPos.DecimalPlaces = 3;
            this.numSoftPos.Location = new System.Drawing.Point(124, 215);
            this.numSoftPos.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numSoftPos.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numSoftPos.Name = "numSoftPos";
            this.numSoftPos.Size = new System.Drawing.Size(90, 31);
            this.numSoftPos.TabIndex = 14;
            this.numSoftPos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSoftPos.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(10, 250);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(100, 32);
            this.btnApply.TabIndex = 15;
            this.btnApply.Text = "应用参数";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnServoOn
            // 
            this.btnServoOn.Location = new System.Drawing.Point(120, 250);
            this.btnServoOn.Name = "btnServoOn";
            this.btnServoOn.Size = new System.Drawing.Size(100, 32);
            this.btnServoOn.TabIndex = 16;
            this.btnServoOn.Text = "伺服使能";
            this.btnServoOn.UseVisualStyleBackColor = true;
            this.btnServoOn.Click += new System.EventHandler(this.btnServoOn_Click);
            // 
            // btnServoOff
            // 
            this.btnServoOff.Location = new System.Drawing.Point(230, 250);
            this.btnServoOff.Name = "btnServoOff";
            this.btnServoOff.Size = new System.Drawing.Size(108, 32);
            this.btnServoOff.TabIndex = 17;
            this.btnServoOff.Text = "断使能";
            this.btnServoOff.UseVisualStyleBackColor = true;
            this.btnServoOff.Click += new System.EventHandler(this.btnServoOff_Click);
            // 
            // gbStatus
            // 
            this.gbStatus.Controls.Add(this.lblPosCap);
            this.gbStatus.Controls.Add(this.lblPosValue);
            this.gbStatus.Controls.Add(this.lblRunCap);
            this.gbStatus.Controls.Add(this.lblRunValue);
            this.gbStatus.Controls.Add(this.lblServoCap);
            this.gbStatus.Controls.Add(this.lblServoValue);
            this.gbStatus.Controls.Add(this.lblAlmCap);
            this.gbStatus.Controls.Add(this.lblAlmValue);
            this.gbStatus.Controls.Add(this.lblInpCap);
            this.gbStatus.Controls.Add(this.lblInpValue);
            this.gbStatus.Controls.Add(this.lblLimCap);
            this.gbStatus.Controls.Add(this.lblLimValue);
            this.gbStatus.Controls.Add(this.lblOrgCap);
            this.gbStatus.Controls.Add(this.lblOrgValue);
            this.gbStatus.Controls.Add(this.lblStatusHint);
            this.gbStatus.Location = new System.Drawing.Point(366, 72);
            this.gbStatus.Name = "gbStatus";
            this.gbStatus.Size = new System.Drawing.Size(352, 306);
            this.gbStatus.TabIndex = 2;
            this.gbStatus.TabStop = false;
            this.gbStatus.Text = "③ 状态监视";
            // 
            // lblPosCap
            // 
            this.lblPosCap.Location = new System.Drawing.Point(12, 30);
            this.lblPosCap.Name = "lblPosCap";
            this.lblPosCap.Size = new System.Drawing.Size(90, 22);
            this.lblPosCap.TabIndex = 0;
            this.lblPosCap.Text = "当前位置";
            this.lblPosCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosValue
            // 
            this.lblPosValue.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblPosValue.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblPosValue.Location = new System.Drawing.Point(104, 26);
            this.lblPosValue.Name = "lblPosValue";
            this.lblPosValue.Size = new System.Drawing.Size(230, 28);
            this.lblPosValue.TabIndex = 1;
            this.lblPosValue.Text = "0.000";
            this.lblPosValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRunCap
            // 
            this.lblRunCap.Location = new System.Drawing.Point(12, 60);
            this.lblRunCap.Name = "lblRunCap";
            this.lblRunCap.Size = new System.Drawing.Size(90, 22);
            this.lblRunCap.TabIndex = 2;
            this.lblRunCap.Text = "运行状态";
            this.lblRunCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRunValue
            // 
            this.lblRunValue.Location = new System.Drawing.Point(104, 60);
            this.lblRunValue.Name = "lblRunValue";
            this.lblRunValue.Size = new System.Drawing.Size(230, 22);
            this.lblRunValue.TabIndex = 3;
            this.lblRunValue.Text = "—";
            this.lblRunValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblServoCap
            // 
            this.lblServoCap.Location = new System.Drawing.Point(12, 92);
            this.lblServoCap.Name = "lblServoCap";
            this.lblServoCap.Size = new System.Drawing.Size(90, 22);
            this.lblServoCap.TabIndex = 4;
            this.lblServoCap.Text = "伺服使能";
            this.lblServoCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblServoValue
            // 
            this.lblServoValue.Location = new System.Drawing.Point(104, 92);
            this.lblServoValue.Name = "lblServoValue";
            this.lblServoValue.Size = new System.Drawing.Size(230, 22);
            this.lblServoValue.TabIndex = 5;
            this.lblServoValue.Text = "—";
            this.lblServoValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAlmCap
            // 
            this.lblAlmCap.Location = new System.Drawing.Point(12, 124);
            this.lblAlmCap.Name = "lblAlmCap";
            this.lblAlmCap.Size = new System.Drawing.Size(90, 22);
            this.lblAlmCap.TabIndex = 6;
            this.lblAlmCap.Text = "伺服报警";
            this.lblAlmCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAlmValue
            // 
            this.lblAlmValue.Location = new System.Drawing.Point(104, 124);
            this.lblAlmValue.Name = "lblAlmValue";
            this.lblAlmValue.Size = new System.Drawing.Size(230, 22);
            this.lblAlmValue.TabIndex = 7;
            this.lblAlmValue.Text = "—";
            this.lblAlmValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblInpCap
            // 
            this.lblInpCap.Location = new System.Drawing.Point(12, 156);
            this.lblInpCap.Name = "lblInpCap";
            this.lblInpCap.Size = new System.Drawing.Size(90, 22);
            this.lblInpCap.TabIndex = 8;
            this.lblInpCap.Text = "到位信号";
            this.lblInpCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInpValue
            // 
            this.lblInpValue.Location = new System.Drawing.Point(104, 156);
            this.lblInpValue.Name = "lblInpValue";
            this.lblInpValue.Size = new System.Drawing.Size(230, 22);
            this.lblInpValue.TabIndex = 9;
            this.lblInpValue.Text = "—";
            this.lblInpValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblLimCap
            // 
            this.lblLimCap.Location = new System.Drawing.Point(12, 188);
            this.lblLimCap.Name = "lblLimCap";
            this.lblLimCap.Size = new System.Drawing.Size(90, 22);
            this.lblLimCap.TabIndex = 10;
            this.lblLimCap.Text = "限位 (负/正)";
            this.lblLimCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLimValue
            // 
            this.lblLimValue.Location = new System.Drawing.Point(104, 188);
            this.lblLimValue.Name = "lblLimValue";
            this.lblLimValue.Size = new System.Drawing.Size(230, 22);
            this.lblLimValue.TabIndex = 11;
            this.lblLimValue.Text = "—";
            this.lblLimValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOrgCap
            // 
            this.lblOrgCap.Location = new System.Drawing.Point(12, 220);
            this.lblOrgCap.Name = "lblOrgCap";
            this.lblOrgCap.Size = new System.Drawing.Size(90, 22);
            this.lblOrgCap.TabIndex = 12;
            this.lblOrgCap.Text = "原点信号";
            this.lblOrgCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOrgValue
            // 
            this.lblOrgValue.Location = new System.Drawing.Point(104, 220);
            this.lblOrgValue.Name = "lblOrgValue";
            this.lblOrgValue.Size = new System.Drawing.Size(230, 22);
            this.lblOrgValue.TabIndex = 13;
            this.lblOrgValue.Text = "—";
            this.lblOrgValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStatusHint
            // 
            this.lblStatusHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatusHint.Location = new System.Drawing.Point(12, 250);
            this.lblStatusHint.Name = "lblStatusHint";
            this.lblStatusHint.Size = new System.Drawing.Size(330, 44);
            this.lblStatusHint.TabIndex = 14;
            this.lblStatusHint.Text = "以上状态每 200ms 刷新一次；灰色“—”表示未连接或该信号未接。";
            // 
            // gbMotion
            // 
            this.gbMotion.Controls.Add(this.lblSpdCap);
            this.gbMotion.Controls.Add(this.numSpeed);
            this.gbMotion.Controls.Add(this.btnJogNeg);
            this.gbMotion.Controls.Add(this.btnJogPos);
            this.gbMotion.Controls.Add(this.lblRelCap);
            this.gbMotion.Controls.Add(this.numRel);
            this.gbMotion.Controls.Add(this.btnRelMove);
            this.gbMotion.Controls.Add(this.lblAbsCap);
            this.gbMotion.Controls.Add(this.numAbs);
            this.gbMotion.Controls.Add(this.btnAbsMove);
            this.gbMotion.Controls.Add(this.btnHome);
            this.gbMotion.Controls.Add(this.btnStop);
            this.gbMotion.Controls.Add(this.btnEStop);
            this.gbMotion.Controls.Add(this.lblMotionHint);
            this.gbMotion.Location = new System.Drawing.Point(726, 72);
            this.gbMotion.Name = "gbMotion";
            this.gbMotion.Size = new System.Drawing.Size(374, 306);
            this.gbMotion.TabIndex = 3;
            this.gbMotion.TabStop = false;
            this.gbMotion.Text = "④ 运动控制";
            // 
            // lblSpdCap
            // 
            this.lblSpdCap.Location = new System.Drawing.Point(10, 26);
            this.lblSpdCap.Name = "lblSpdCap";
            this.lblSpdCap.Size = new System.Drawing.Size(100, 20);
            this.lblSpdCap.TabIndex = 0;
            this.lblSpdCap.Text = "速度 (单位/s)";
            this.lblSpdCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSpeed
            // 
            this.numSpeed.DecimalPlaces = 3;
            this.numSpeed.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numSpeed.Location = new System.Drawing.Point(116, 23);
            this.numSpeed.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numSpeed.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            196608});
            this.numSpeed.Name = "numSpeed";
            this.numSpeed.Size = new System.Drawing.Size(100, 31);
            this.numSpeed.TabIndex = 1;
            this.numSpeed.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numSpeed.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnJogNeg
            // 
            this.btnJogNeg.Location = new System.Drawing.Point(10, 58);
            this.btnJogNeg.Name = "btnJogNeg";
            this.btnJogNeg.Size = new System.Drawing.Size(170, 44);
            this.btnJogNeg.TabIndex = 2;
            this.btnJogNeg.Text = "◀ 负向点动（按住）";
            this.btnJogNeg.UseVisualStyleBackColor = true;
            this.btnJogNeg.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogNeg_MouseDown);
            this.btnJogNeg.MouseLeave += new System.EventHandler(this.btnJog_MouseLeave);
            this.btnJogNeg.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnJog_MouseUp);
            // 
            // btnJogPos
            // 
            this.btnJogPos.Location = new System.Drawing.Point(192, 58);
            this.btnJogPos.Name = "btnJogPos";
            this.btnJogPos.Size = new System.Drawing.Size(170, 44);
            this.btnJogPos.TabIndex = 3;
            this.btnJogPos.Text = "正向点动（按住）▶";
            this.btnJogPos.UseVisualStyleBackColor = true;
            this.btnJogPos.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogPos_MouseDown);
            this.btnJogPos.MouseLeave += new System.EventHandler(this.btnJog_MouseLeave);
            this.btnJogPos.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnJog_MouseUp);
            // 
            // lblRelCap
            // 
            this.lblRelCap.Location = new System.Drawing.Point(10, 118);
            this.lblRelCap.Name = "lblRelCap";
            this.lblRelCap.Size = new System.Drawing.Size(66, 20);
            this.lblRelCap.TabIndex = 4;
            this.lblRelCap.Text = "相对距离";
            this.lblRelCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numRel
            // 
            this.numRel.DecimalPlaces = 3;
            this.numRel.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numRel.Location = new System.Drawing.Point(80, 113);
            this.numRel.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numRel.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numRel.Name = "numRel";
            this.numRel.Size = new System.Drawing.Size(110, 31);
            this.numRel.TabIndex = 5;
            this.numRel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numRel.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // btnRelMove
            // 
            this.btnRelMove.Location = new System.Drawing.Point(200, 111);
            this.btnRelMove.Name = "btnRelMove";
            this.btnRelMove.Size = new System.Drawing.Size(162, 30);
            this.btnRelMove.TabIndex = 6;
            this.btnRelMove.Text = "相对移动";
            this.btnRelMove.UseVisualStyleBackColor = true;
            this.btnRelMove.Click += new System.EventHandler(this.btnRelMove_Click);
            // 
            // lblAbsCap
            // 
            this.lblAbsCap.Location = new System.Drawing.Point(10, 154);
            this.lblAbsCap.Name = "lblAbsCap";
            this.lblAbsCap.Size = new System.Drawing.Size(66, 20);
            this.lblAbsCap.TabIndex = 7;
            this.lblAbsCap.Text = "绝对位置";
            this.lblAbsCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numAbs
            // 
            this.numAbs.DecimalPlaces = 3;
            this.numAbs.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numAbs.Location = new System.Drawing.Point(80, 149);
            this.numAbs.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numAbs.Minimum = new decimal(new int[] {
            1000000,
            0,
            0,
            -2147483648});
            this.numAbs.Name = "numAbs";
            this.numAbs.Size = new System.Drawing.Size(110, 31);
            this.numAbs.TabIndex = 8;
            this.numAbs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnAbsMove
            // 
            this.btnAbsMove.Location = new System.Drawing.Point(200, 147);
            this.btnAbsMove.Name = "btnAbsMove";
            this.btnAbsMove.Size = new System.Drawing.Size(162, 30);
            this.btnAbsMove.TabIndex = 9;
            this.btnAbsMove.Text = "绝对移动";
            this.btnAbsMove.UseVisualStyleBackColor = true;
            this.btnAbsMove.Click += new System.EventHandler(this.btnAbsMove_Click);
            // 
            // btnHome
            // 
            this.btnHome.Location = new System.Drawing.Point(10, 192);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(112, 36);
            this.btnHome.TabIndex = 10;
            this.btnHome.Text = "单轴回零";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(128, 192);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(112, 36);
            this.btnStop.TabIndex = 11;
            this.btnStop.Text = "停止";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnEStop
            // 
            this.btnEStop.BackColor = System.Drawing.Color.Firebrick;
            this.btnEStop.ForeColor = System.Drawing.Color.White;
            this.btnEStop.Location = new System.Drawing.Point(246, 192);
            this.btnEStop.Name = "btnEStop";
            this.btnEStop.Size = new System.Drawing.Size(116, 36);
            this.btnEStop.TabIndex = 12;
            this.btnEStop.Text = "急停";
            this.btnEStop.UseVisualStyleBackColor = false;
            this.btnEStop.Click += new System.EventHandler(this.btnEStop_Click);
            // 
            // lblMotionHint
            // 
            this.lblMotionHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblMotionHint.Location = new System.Drawing.Point(10, 236);
            this.lblMotionHint.Name = "lblMotionHint";
            this.lblMotionHint.Size = new System.Drawing.Size(354, 64);
            this.lblMotionHint.TabIndex = 13;
            this.lblMotionHint.Text = "点动按钮要“按住”，松开即减速停；急停为立即停（不含硬件急停回路）。";
            // 
            // gbIO
            // 
            this.gbIO.Controls.Add(this.lblInCap);
            this.gbIO.Controls.Add(this.lblOutCap);
            this.gbIO.Controls.Add(this.lblIoHint);
            this.gbIO.Location = new System.Drawing.Point(8, 384);
            this.gbIO.Name = "gbIO";
            this.gbIO.Size = new System.Drawing.Size(1092, 148);
            this.gbIO.TabIndex = 4;
            this.gbIO.TabStop = false;
            this.gbIO.Text = "⑤ 通用 IO（IN / OUT 各 16 点）";
            // 
            // lblInCap
            // 
            this.lblInCap.Location = new System.Drawing.Point(12, 22);
            this.lblInCap.Name = "lblInCap";
            this.lblInCap.Size = new System.Drawing.Size(60, 20);
            this.lblInCap.TabIndex = 0;
            this.lblInCap.Text = "输入 IN";
            // 
            // lblOutCap
            // 
            this.lblOutCap.Location = new System.Drawing.Point(12, 64);
            this.lblOutCap.Name = "lblOutCap";
            this.lblOutCap.Size = new System.Drawing.Size(60, 20);
            this.lblOutCap.TabIndex = 1;
            this.lblOutCap.Text = "输出 OUT";
            // 
            // lblIoHint
            // 
            this.lblIoHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblIoHint.Location = new System.Drawing.Point(12, 104);
            this.lblIoHint.Name = "lblIoHint";
            this.lblIoHint.Size = new System.Drawing.Size(1064, 34);
            this.lblIoHint.TabIndex = 2;
            this.lblIoHint.Text = "输入点每 200ms 刷新（只显示，不可点）；输出点为按钮样式，点一下翻转一次，对应接线盒 Y 端子。";
            // 
            // gbLog
            // 
            this.gbLog.Controls.Add(this.txtLog);
            this.gbLog.Location = new System.Drawing.Point(8, 538);
            this.gbLog.Name = "gbLog";
            this.gbLog.Size = new System.Drawing.Size(1092, 154);
            this.gbLog.TabIndex = 5;
            this.gbLog.TabStop = false;
            this.gbLog.Text = "⑥ 运行日志";
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtLog.Location = new System.Drawing.Point(10, 20);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(1070, 124);
            this.txtLog.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1108, 700);
            this.Controls.Add(this.gbLog);
            this.Controls.Add(this.gbIO);
            this.Controls.Add(this.gbMotion);
            this.Controls.Add(this.gbStatus);
            this.Controls.Add(this.gbAxis);
            this.Controls.Add(this.gbConn);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "雷赛 DMC3800 运控调试台";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.gbConn.ResumeLayout(false);
            this.gbConn.PerformLayout();
            this.gbAxis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numEquiv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxVel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAcc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDec)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoftNeg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSoftPos)).EndInit();
            this.gbStatus.ResumeLayout(false);
            this.gbMotion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAbs)).EndInit();
            this.gbIO.ResumeLayout(false);
            this.gbLog.ResumeLayout(false);
            this.gbLog.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbConn;
        private System.Windows.Forms.Button btnInit;
        private System.Windows.Forms.Button btnCloseCard;
        private System.Windows.Forms.Button btnResetCard;
        private System.Windows.Forms.Button btnEmgReset;
        private System.Windows.Forms.CheckBox chkSim;
        private System.Windows.Forms.Label lblCard;
        private System.Windows.Forms.GroupBox gbAxis;
        private System.Windows.Forms.Label lblAxisCap;
        private System.Windows.Forms.ComboBox cboAxis;
        private System.Windows.Forms.Label lblAxisHint;
        private System.Windows.Forms.Label lblEquivCap;
        private System.Windows.Forms.NumericUpDown numEquiv;
        private System.Windows.Forms.Label lblMaxVelCap;
        private System.Windows.Forms.NumericUpDown numMaxVel;
        private System.Windows.Forms.Label lblAccCap;
        private System.Windows.Forms.NumericUpDown numAcc;
        private System.Windows.Forms.Label lblDecCap;
        private System.Windows.Forms.NumericUpDown numDec;
        private System.Windows.Forms.Label lblSoftNegCap;
        private System.Windows.Forms.NumericUpDown numSoftNeg;
        private System.Windows.Forms.Label lblSoftPosCap;
        private System.Windows.Forms.NumericUpDown numSoftPos;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnServoOn;
        private System.Windows.Forms.Button btnServoOff;
        private System.Windows.Forms.GroupBox gbStatus;
        private System.Windows.Forms.Label lblPosCap;
        private System.Windows.Forms.Label lblPosValue;
        private System.Windows.Forms.Label lblRunCap;
        private System.Windows.Forms.Label lblRunValue;
        private System.Windows.Forms.Label lblServoCap;
        private System.Windows.Forms.Label lblServoValue;
        private System.Windows.Forms.Label lblAlmCap;
        private System.Windows.Forms.Label lblAlmValue;
        private System.Windows.Forms.Label lblInpCap;
        private System.Windows.Forms.Label lblInpValue;
        private System.Windows.Forms.Label lblLimCap;
        private System.Windows.Forms.Label lblLimValue;
        private System.Windows.Forms.Label lblOrgCap;
        private System.Windows.Forms.Label lblOrgValue;
        private System.Windows.Forms.Label lblStatusHint;
        private System.Windows.Forms.GroupBox gbMotion;
        private System.Windows.Forms.Label lblSpdCap;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.Button btnJogNeg;
        private System.Windows.Forms.Button btnJogPos;
        private System.Windows.Forms.Label lblRelCap;
        private System.Windows.Forms.NumericUpDown numRel;
        private System.Windows.Forms.Button btnRelMove;
        private System.Windows.Forms.Label lblAbsCap;
        private System.Windows.Forms.NumericUpDown numAbs;
        private System.Windows.Forms.Button btnAbsMove;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnEStop;
        private System.Windows.Forms.Label lblMotionHint;
        private System.Windows.Forms.GroupBox gbIO;
        private System.Windows.Forms.Label lblInCap;
        private System.Windows.Forms.Label lblOutCap;
        private System.Windows.Forms.Label lblIoHint;
        private System.Windows.Forms.GroupBox gbLog;
        private System.Windows.Forms.TextBox txtLog;
    }
}