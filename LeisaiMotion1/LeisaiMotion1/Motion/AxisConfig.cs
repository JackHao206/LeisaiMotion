using System;
using System.Configuration;
using System.Globalization;

namespace LeisaiMotion1.Motion
{
    /// <summary>
    /// 单轴参数。全部使用"工程单位"（mm、度……），由脉冲当量 Equiv 与脉冲换算。
    /// </summary>
    public sealed class AxisConfig
    {
        /// <summary>轴号，0 起。</summary>
        public int AxisIndex { get; set; }

        /// <summary>脉冲当量：走 1 个工程单位需要多少个脉冲。丝杠导程 5mm、10000 脉冲/圈 => 2000。</summary>
        public double Equiv { get; set; } = 2000;

        /// <summary>最大速度，单位/秒。</summary>
        public double MaxVel { get; set; } = 50;

        /// <summary>加速时间，秒。</summary>
        public double AccTime { get; set; } = 0.1;

        /// <summary>减速时间，秒。</summary>
        public double DecTime { get; set; } = 0.1;

        /// <summary>软限位使能。</summary>
        public bool SoftLimitEnable { get; set; }

        /// <summary>软限位负向位置，单位。</summary>
        public double SoftLimitNeg { get; set; } = -100;

        /// <summary>软限位正向位置，单位。</summary>
        public double SoftLimitPos { get; set; } = 100;

        /// <summary>回零方向：1=负向，0=正向。</summary>
        public int HomeDir { get; set; } = 1;

        /// <summary>回零速度，单位/秒。</summary>
        public double HomeVel { get; set; } = 5;

        /// <summary>回零方式：0=原点开关，1=原点+Z相，2=只找限位。</summary>
        public int HomeMode { get; set; }

        /// <summary>回零完成后的偏移量，单位。</summary>
        public double HomeOffset { get; set; }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture,
                "轴{0} 当量{1} 最大速度{2} 加减速{3}/{4}s", AxisIndex, Equiv, MaxVel, AccTime, DecTime);
        }
    }

    /// <summary>
    /// 从 App.config 读取全局参数：轴数量、每轴参数、默认速度。
    /// 只在界面启动时读一次，改完配置文件需重启程序。
    /// </summary>
    public static class MotionSettings
    {
        public static int AxisCount = 8;
        public static double JogVelocity = 5;
        public static AxisConfig[] Axes = new AxisConfig[8];

        public static void Load()
        {
            AxisCount = ReadInt("AxisCount", 8);
            if (AxisCount < 1) AxisCount = 1;
            if (AxisCount > 8) AxisCount = 8;

            JogVelocity = ReadDouble("JogVelocity", 5);

            for (int i = 0; i < Axes.Length; i++)
            {
                var cfg = new AxisConfig { AxisIndex = i };
                string raw = ConfigurationManager.AppSettings["Axis" + i];
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    foreach (string part in raw.Split(';'))
                    {
                        string[] kv = part.Split('=');
                        if (kv.Length != 2) continue;
                        string key = kv[0].Trim().ToLowerInvariant();
                        string val = kv[1].Trim();
                        switch (key)
                        {
                            case "equiv": cfg.Equiv = ReadDouble(val, cfg.Equiv); break;
                            case "maxvel": cfg.MaxVel = ReadDouble(val, cfg.MaxVel); break;
                            case "acc": cfg.AccTime = ReadDouble(val, cfg.AccTime); break;
                            case "dec": cfg.DecTime = ReadDouble(val, cfg.DecTime); break;
                            case "soft": cfg.SoftLimitEnable = ReadBool(val); break;
                            case "softneg": cfg.SoftLimitNeg = ReadDouble(val, cfg.SoftLimitNeg); break;
                            case "softpos": cfg.SoftLimitPos = ReadDouble(val, cfg.SoftLimitPos); break;
                            case "homedir": cfg.HomeDir = (int)ReadDouble(val, cfg.HomeDir); break;
                            case "homevel": cfg.HomeVel = ReadDouble(val, cfg.HomeVel); break;
                            case "homemode": cfg.HomeMode = (int)ReadDouble(val, cfg.HomeMode); break;
                            case "homeoffset": cfg.HomeOffset = ReadDouble(val, cfg.HomeOffset); break;
                        }
                    }
                }
                Axes[i] = cfg;
            }
        }

        private static int ReadInt(string key, int def)
        {
            return (int)ReadDouble(ConfigurationManager.AppSettings[key], def);
        }

        private static double ReadDouble(string text, double def)
        {
            double d;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return d;
            return def;
        }

        private static bool ReadBool(string text)
        {
            bool b;
            if (bool.TryParse(text, out b)) return b;
            return text == "1";
        }
    }
}