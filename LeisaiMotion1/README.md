# 雷赛 DMC3800 上位机调试台（WinForm / .NET Framework 4.8）

一个"能立刻双击运行、接上真卡只需改一处"的最小可用上位机：8 轴轴参数下发、点动、相对/绝对定位、单轴回零、停止、急停与急停复位、板卡复位、伺服使能、状态监视、16 路输入/16 路输出、运行日志。

## 1. 目录结构

```
LeisaiMotion1.sln
LeisaiMotion1/
├─ Program.cs                  程序入口
├─ App.config                  轴参数（脉冲当量、速度、加减速、软限位、回零）
├─ Forms/
│  ├─ MainForm.cs              界面逻辑（按钮事件、200ms 状态刷新、日志）
│  └─ MainForm.Designer.cs     界面布局（可用 VS 设计器直接打开）
└─ Motion/
   ├─ IMotionCard.cs           运动卡接口（界面只依赖它）
   ├─ Dmc3800Card.cs           DMC3800 真卡实现（调用 LTDMC.dll）
   ├─ SimulatedCard.cs         仿真卡（没硬件也能跑通全部按钮）
   ├─ AxisConfig.cs            轴参数 + App.config 读取
   ├─ MotionException.cs       带函数名/错误码的异常
   └─ Native/Ltdmc.cs          所有 P/Invoke 声明（唯一需要按 SDK 核对的文件）
```

## 2. 控件事件绑定在哪

所有按钮/下拉框/窗体的**事件都绑定在 `MainForm.Designer.cs` 的 `InitializeComponent()` 末尾**，用的是 Visual Studio 标准写法：

```csharp
this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
this.btnJogNeg.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnJogNeg_MouseDown);
this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
```

所以在设计器里：选中按钮 → 属性窗口切到闪电图标（事件）页，能看到已绑定的方法名；双击按钮直接跳到方法体。新加按钮时双击生成事件，VS 会自动往这个位置补一行，不必手写。

唯一的例外是 **IO 区那 32 个点位**（IN0~15、OUT0~15）：它们由 `BuildIoPanel()` 在运行时循环生成，所以事件挂在代码里（`output.CheckedChanged += OutBit_CheckedChanged`）。想让它们也进设计器，把循环展开成 32 个 CheckBox 控件即可，逻辑不用改。

## 3. 编译与运行

命令行（无需装 Visual Studio）：

```powershell
cd C:\Users\20660\Desktop\Trae_Test\LeisaiMotion1
dotnet build LeisaiMotion1.sln -c Release
.\LeisaiMotion1\bin\x86\Debug\net48\LeisaiMotion1.exe
```

用 Visual Studio：双击 `LeisaiMotion1.sln` → 平台选 **x86** → F5。

首次运行**不要勾掉“仿真模式”**，直接点【初始化连接】，界面所有按钮都会走仿真逻辑，位置会真的变化，方便先熟悉流程。

## 4. 接真卡的 5 个步骤

1. 关机插卡（DMC3800 是 PCI 卡，不是网口型），确认主板插槽供电正常。
2. 装雷赛驱动（雷赛官网下载对应版本，安装后设备管理器里能看到 DMC3800）。
3. 找到雷赛 SDK 里的 `LTDMC.dll`，复制到 `LeisaiMotion1\LeisaiMotion1\` 目录（csproj 已配置自动复制到输出目录）；若驱动安装时已注册到系统目录，可跳过。
4. 运行程序 → **取消勾选**“仿真模式” → 点【初始化连接】。
5. 先在 `App.config` 里把脉冲当量、最大速度、软限位改成你设备的真实值，再点【应用参数】，最后【伺服使能】。

> 失败提示已经写在界面日志里：`未检测到控制卡` → 卡/驱动/权限问题；`找不到 LTDMC.dll` → DLL 没放对；`找不到函数` → SDK 版本与 `Native/Ltdmc.cs` 不一致。

## 5. 界面按钮 ↔ 雷赛函数对照

| 界面 | 函数 | 说明 |
| --- | --- | --- |
| 初始化连接 | `dmc_board_init` | 返回检测到的卡数，0 即失败 |
| 断开 | `dmc_board_close` | |
| 板卡复位 | `dmc_board_close` + `dmc_board_init` | 复位后卡内参数归零，代码会自动重发各轴参数 |
| 应用参数 | `dmc_set_equiv` / `dmc_set_profile_unit` / `dmc_set_softlimit` / `dmc_set_s_profile` | 脉冲当量按"单位"配置，软限位换算成脉冲 |
| 伺服使能 / 断使能 | `dmc_set_sevon_enable` | |
| 点动（按住） | `dmc_vmove` + 松开 `dmc_stop(axis,0)` | 连续运动，必须自己发停 |
| 相对移动 | `dmc_pmove_unit(axis, dist, 0)` | |
| 绝对移动 | `dmc_pmove_unit(axis, pos, 1)` | |
| 单轴回零 | `dmc_set_homemode` + `dmc_home_move` | 回零前先按 `App.config` 配好方向/方式 |
| 停止 | `dmc_stop(axis, 0)` | 减速停，按速度曲线 |
| 急停 | `dmc_stop(axis, 1)` | 立即停；**软件急停，不等于硬件急停回路** |
| 急停复位 | `dmc_stop` → `dmc_write_erc` 脉冲 → 重新使能 | 对应现场"清报警+回使能" |
| 状态监视 | `dmc_axis_io_status` / `dmc_get_position_unit` / `dmc_check_done` | 200ms 定时刷新 |
| 输出点 | `dmc_write_outbit(card, bit, on)` | |
| 输入点 | `dmc_read_inbit(card, bit)` | |

## 6. 几个容易踩的坑

- **必须 x86**：雷赛 `LTDMC.dll` 绝大多数是 32 位，工程已锁 `PlatformTarget=x86`，改成 AnyCPU 会报"试图加载格式不正确的程序"。
- **管理员运行**：部分系统上不提升权限会导致 `dmc_board_init` 直接返回 0。
- **参数不会自己生效**：初始化后不调 `dmc_set_equiv` / `dmc_set_profile_unit`，速度和距离都按卡内默认值走，表现就是"走多走少/速度不对"。
- **软限位单位**：`dmc_set_softlimit` 收的是**脉冲**，代码里已经乘过脉冲当量，界面上填的仍是工程单位。
- **回零偏移**：`dmc_set_homemode` 的 `escape_step` 也是脉冲，代码已按当量换算。
- **急停复位没反应**：急停会置一个"锁定"标志，运动类指令全部拦下。所以代码里分成两道校验：`EnsureReady()`（卡可用 + 未急停，给点动/定位用）和 `IsCardReady()`（只看卡是否连接，给【急停复位】【板卡复位】用）。你自己再加按钮时别用错。
- **急停复位不等于排故**：真实现场要把硬件急停回路、驱动器报警原因处理好再复位，否则会反复报警。

## 7. 阶段划分建议

- 第 1 阶段（已完成）：单轴基础功能 + 状态 + IO，够跑通接线与调试。
- 第 2 阶段：多轴联动（直线插补 `dmc_line_unit`）、点位表、自动流程状态机。
- 第 3 阶段：参数持久化（SQLite/ini）、报警历史、权限与配方管理。

## 8. 还需要你确认的信息

1. DMC3800 是 PCI 插槽卡（`LTDMC.dll`，`dmc_*` 函数）还是你实际拿到的是网口/EtherCAT 型（`LTSMC.dll`，`smc_*` 函数）？两套函数名完全不同，本工程按 PCI 版写的。
2. 一共几轴？每轴是步进还是伺服（伺服才有 ALM/INP/ERC，需要接这几根线）。
3. 机械参数：丝杠导程或减速比、驱动器细分数 → 我帮你算脉冲当量。
4. 速度用 mm/s 还是 mm/min？现场习惯哪个单位。
5. 是否需要硬件急停回路（外部按钮串进驱动器使能）——软件急停不能替代它。
