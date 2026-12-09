using System.Runtime.InteropServices;

namespace LeisaiMotion1.Motion.Native
{
    /// <summary>
    /// 雷赛 LTDMC.dll 原生函数声明。
    ///
    /// 【为什么全部集中在这一个文件】
    /// 雷赛不同版本的 SDK，函数名偶尔有出入（尤其伺服专用函数与状态字）。
    /// 一旦你手上的 SDK 与这里对不上，只需要改这个文件，其余代码不受影响。
    ///
    /// 【怎么核对】
    /// 打开雷赛安装目录里的 LTDMC.h / 《DMC3000 系列用户使用手册》第 9 章 API 说明，
    /// 逐个函数名核对即可；参数顺序、类型必须与头文件完全一致。
    ///
    /// 【返回值约定】
    /// 除特别说明外：0 = 成功，非 0 = 错误（错误码含义见手册附录）。
    /// dmc_board_init 特殊：返回检测到的卡数量，0 表示没找到卡。
    /// </summary>
    internal static class Ltdmc
    {
        private const string DllName = "LTDMC.dll";

        // ================= 板卡级 =================

        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_board_init();

        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_board_close();

        // ================= 轴参数 =================

        /// <summary>脉冲输出模式，0 = 脉冲+方向（正逻辑），最常用。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_pulse_outmode(ushort axis, ushort outmode);

        /// <summary>脉冲当量：1 个工程单位 = equiv 个脉冲。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_equiv(ushort axis, double equiv);

        /// <summary>速度曲线（单位模式）：起始速度、最大速度、加速时间、减速时间。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_profile_unit(ushort axis, double minVel, double maxVel, double tAcc, double tDec);

        /// <summary>S 曲线，0 = 梯形曲线。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_s_profile(ushort axis, ushort sMode, double sPara);

        /// <summary>软限位：sourceSel 0 表示用当前指令位置判断。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_softlimit(ushort axis, ushort enable, ushort sourceSel, int posValue, int negValue);

        // ================= 运动 =================

        /// <summary>单位模式点位运动。posiMode：0 = 相对，1 = 绝对。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_pmove_unit(ushort axis, double dist, ushort posiMode);

        /// <summary>连续运动。dir：0 = 负向，1 = 正向（部分版本用 -1/+1，按手册为准）。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_vmove(ushort axis, ushort dir);

        /// <summary>停止。stopMode：0 = 减速停，1 = 立即停。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_stop(ushort axis, ushort stopMode);

        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern double dmc_get_position_unit(ushort axis);

        /// <summary>1 = 到位/停止，0 = 运行中。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_check_done(ushort axis);

        // ================= 回零 =================

        /// <summary>
        /// 回零参数。homeDir：0 正 / 1 负；velMode：0 低速 / 1 高速；
        /// homeMode：0 原点开关 / 1 原点+Z相 / 2 只找限位；escapeStep：回零后偏移距离。
        /// </summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_homemode(ushort axis, ushort homeDir, ushort velMode, double homeVel, ushort homeMode, double escapeStep);

        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_home_move(ushort axis);

        /// <summary>1 = 回零成功，0 = 未完成/失败。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_get_home_result(ushort axis);

        // ================= 伺服专用 =================

        /// <summary>伺服使能输出（SEVON）。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_set_sevon_enable(ushort axis, ushort onOff);

        /// <summary>读取轴状态字：bit0 报警 / bit1 正限位 / bit2 负限位 / bit3 原点 / bit5 到位 / bit6 使能。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_axis_io_status(ushort axis, out ushort status);

        /// <summary>伺服误差清除输出（ERC），用于清伺服报警。</summary>
        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_write_erc(ushort axis, ushort onOff);

        // ================= 通用 IO =================

        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_read_inbit(ushort cardNo, ushort bitNo);

        [DllImport(DllName, CallingConvention = CallingConvention.StdCall)]
        internal static extern ushort dmc_write_outbit(ushort cardNo, ushort bitNo, ushort onOff);
    }
}