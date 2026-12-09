using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace LeisaiMotion1.Motion
{
    /// <summary>
    /// 仿真卡：没有硬件、没有装 SDK 时也能把整个界面跑起来。
    /// 位置用"匀速直线 + 到达目标即停"的简化模型推算，足够验证界面逻辑与按钮流程。
    /// </summary>
    public sealed class SimulatedCard : IMotionCard
    {
        private sealed class AxisSim
        {
            public double Position;
            public double Target;
            public double Velocity;      // 单位/秒，带符号
            public bool Moving;
            public bool Infinite;        // 点动：没有目标点，一直走
            public bool ServoOn;
            public bool Alarm;
            public bool HomeOk;
        }

        private readonly int _axisCount;
        private readonly AxisSim[] _axes;
        private readonly bool[] _inBits = new bool[32];
        private readonly bool[] _outBits = new bool[32];
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private readonly double[] _lastTickMs;
        private bool _opened;

        public SimulatedCard(int axisCount)
        {
            _axisCount = axisCount;
            _axes = new AxisSim[axisCount];
            _lastTickMs = new double[axisCount];
            for (int i = 0; i < axisCount; i++)
            {
                _axes[i] = new AxisSim();
                _lastTickMs[i] = _clock.Elapsed.TotalMilliseconds;
            }
        }

        public string Name { get { return "仿真卡(无硬件)"; } }
        public bool IsOpen { get { return _opened; } }
        public int AxisCount { get { return _axisCount; } }

        public bool Open(out string message)
        {
            _opened = true;
            message = "仿真模式已启动，共 " + _axisCount + " 轴。位置/状态均为软件模拟，不会真的动电机。";
            return true;
        }

        public void Close()
        {
            _opened = false;
        }

        public void ResetCard()
        {
            for (int i = 0; i < _axisCount; i++)
            {
                AxisSim a = _axes[i];
                a.Moving = false;
                a.Infinite = false;
                a.Velocity = 0;
                a.Alarm = false;
            }
        }

        public void ApplyAxisConfig(AxisConfig cfg) { }

        public void SetServoOn(int axis, bool on)
        {
            _axes[axis].ServoOn = on;
        }

        public bool GetServoOn(int axis) { return _axes[axis].ServoOn; }
        public bool GetAlarm(int axis) { return _axes[axis].Alarm; }
        public bool GetInPosition(int axis) { return !_axes[axis].Moving; }
        public bool GetLimitPos(int axis) { return false; }
        public bool GetLimitNeg(int axis) { return false; }
        public bool GetHomeSensor(int axis) { return _axes[axis].Position == 0; }

        public double GetPosition(int axis)
        {
            Update(axis);
            return _axes[axis].Position;
        }

        public bool IsDone(int axis)
        {
            Update(axis);
            return !_axes[axis].Moving;
        }

        public void MoveAbs(int axis, double position, double velocity)
        {
            Update(axis);
            AxisSim a = _axes[axis];
            a.Target = position;
            a.Velocity = Math.Sign(position - a.Position) * Math.Abs(velocity);
            if (Math.Abs(position - a.Position) < 1e-9) { a.Moving = false; return; }
            a.Infinite = false;
            a.Moving = true;
        }

        public void MoveRel(int axis, double distance, double velocity)
        {
            Update(axis);
            MoveAbs(axis, _axes[axis].Position + distance, velocity);
        }

        public void JogStart(int axis, int direction, double velocity)
        {
            Update(axis);
            AxisSim a = _axes[axis];
            a.Velocity = (direction >= 0 ? 1 : -1) * Math.Abs(velocity);
            a.Infinite = true;
            a.Moving = true;
        }

        public void Stop(int axis)
        {
            Update(axis);
            _axes[axis].Moving = false;
            _axes[axis].Infinite = false;
        }

        public void EStop(int axis)
        {
            Stop(axis);
        }

        public void Home(int axis, AxisConfig cfg)
        {
            Update(axis);
            AxisSim a = _axes[axis];
            a.HomeOk = false;
            MoveAbs(axis, 0, cfg.HomeVel > 0 ? cfg.HomeVel : 5);
        }

        public bool GetHomeResult(int axis)
        {
            Update(axis);
            AxisSim a = _axes[axis];
            if (!a.Moving && Math.Abs(a.Position) < 1e-9) a.HomeOk = true;
            return a.HomeOk;
        }

        public void ClearAlarm(int axis)
        {
            AxisSim a = _axes[axis];
            a.Alarm = false;
            a.ServoOn = true;
        }

        public bool ReadInBit(int bit)
        {
            return bit >= 0 && bit < _inBits.Length && _inBits[bit];
        }

        public void WriteOutBit(int bit, bool value)
        {
            if (bit >= 0 && bit < _outBits.Length) _outBits[bit] = value;
        }

        /// <summary>按时间推进位置。界面每 200ms 取一次位置，够用了。</summary>
        private void Update(int axis)
        {
            AxisSim a = _axes[axis];
            double now = _clock.Elapsed.TotalMilliseconds;
            double dt = (now - _lastTickMs[axis]) / 1000.0;
            _lastTickMs[axis] = now;

            if (!a.Moving || dt <= 0 || a.Velocity == 0) return;

            if (a.Infinite)
            {
                a.Position += a.Velocity * dt;
                return;
            }

            double remain = a.Target - a.Position;
            double step = a.Velocity * dt;
            if (Math.Abs(step) >= Math.Abs(remain))
            {
                a.Position = a.Target;
                a.Moving = false;
            }
            else
            {
                a.Position += step;
            }
        }
    }
}