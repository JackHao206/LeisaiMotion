using System;

namespace LeisaiMotion1.Motion
{
    /// <summary>
    /// 运动控制相关的异常。原生函数返回非 0 时抛出，带上函数名和错误码，方便现场定位。
    /// </summary>
    public class MotionException : Exception
    {
        public string Function { get; private set; }
        public int ErrorCode { get; private set; }

        public MotionException(string function, int errorCode, string message)
            : base(message)
        {
            Function = function;
            ErrorCode = errorCode;
        }
    }

    /// <summary>
    /// 运动控制卡统一接口。
    /// 上层界面只依赖这个接口，所以"真卡"与"仿真卡"可以随时切换，界面代码一行都不用改。
    /// </summary>
    public interface IMotionCard
    {
        /// <summary>卡名字，用于界面显示。</summary>
        string Name { get; }

        /// <summary>是否已成功初始化。</summary>
        bool IsOpen { get; }

        /// <summary>轴数量。</summary>
        int AxisCount { get; }

        /// <summary>初始化（对应 dmc_board_init）。失败时 message 里给出可直接照做的排查建议。</summary>
        bool Open(out string message);

        /// <summary>关闭（对应 dmc_board_close）。</summary>
        void Close();

        /// <summary>板卡复位：关板 -> 重新初始化 -> 重新下发轴参数。</summary>
        void ResetCard();

        /// <summary>下发单轴参数：脉冲当量、速度曲线、软限位。</summary>
        void ApplyAxisConfig(AxisConfig cfg);

        void SetServoOn(int axis, bool on);
        bool GetServoOn(int axis);
        bool GetAlarm(int axis);
        bool GetInPosition(int axis);
        bool GetLimitPos(int axis);
        bool GetLimitNeg(int axis);
        bool GetHomeSensor(int axis);

        /// <summary>当前位置（工程单位）。</summary>
        double GetPosition(int axis);

        /// <summary>是否到位（停止）。</summary>
        bool IsDone(int axis);

        /// <summary>绝对定位，posi_mode = 1。</summary>
        void MoveAbs(int axis, double position, double velocity);

        /// <summary>相对定位，posi_mode = 0。</summary>
        void MoveRel(int axis, double distance, double velocity);

        /// <summary>连续运动（点动）：direction 1=正向，-1=负向。</summary>
        void JogStart(int axis, int direction, double velocity);

        /// <summary>减速停止。</summary>
        void Stop(int axis);

        /// <summary>立即停止（急停）。</summary>
        void EStop(int axis);

        /// <summary>启动回零。</summary>
        void Home(int axis, AxisConfig cfg);

        /// <summary>回零是否成功。</summary>
        bool GetHomeResult(int axis);

        /// <summary>清除报警：停轴 -> 清伺服报警 -> 重新使能。</summary>
        void ClearAlarm(int axis);

        bool ReadInBit(int bit);
        void WriteOutBit(int bit, bool value);
    }
}