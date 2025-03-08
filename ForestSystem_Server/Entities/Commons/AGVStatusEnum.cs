using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Web;

namespace ForestSystem_Server.Entities
{
    public static class AGVStatusEnum
    {
        /// <summary>
        /// 取得枚举值数
        /// </summary>
        /// <param name="EnumObject">枚举对象</param>
        /// <returns>枚举值数</returns>
        public static int GetEnumValue(this System.Enum EnumObject)
        {
            int intValue = (int)System.Enum.Parse(EnumObject.GetType(), EnumObject.ToString(), true);
            return intValue;
        }

        /// <summary>
        /// 取得枚举描述
        /// </summary>
        /// <param name="e"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetEnumDesc(Type e, int value)
        {
            FieldInfo[] fields = e.GetFields();
            for (int i = 1, count = fields.Length; i < count; i++)
            {
                if (fields[i].FieldType.IsEnum)
                {
                    if (((int)Enum.Parse(e, fields[i].Name)) == value)
                    {
                        DescriptionAttribute[] EnumAttributes =
                                    (DescriptionAttribute[])fields[i].GetCustomAttributes(typeof(DescriptionAttribute), false);
                        if (EnumAttributes.Length > 0)
                        {
                            return EnumAttributes[0].Description;
                        }
                    }
                }
            }
            return "";
        }
        /// <summary>
        /// 取得枚举
        /// </summary>
        /// <param name="enumType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetEnumKey(Type enumType, int value)
        {
            try
            {
                FieldInfo[] fields = enumType.GetFields();
                string sa = "";
                foreach (var field in fields)
                {
                    if (field.FieldType.IsEnum)
                    {
                        var key = field.Name; // 枚举名
                        var enumValue = Enum.Parse(enumType, key); // 枚举值
                        if (Convert.ToInt32(enumValue) == value)
                        {
                            DescriptionAttribute aa = field.GetCustomAttribute(typeof(DescriptionAttribute)) as DescriptionAttribute;
                            sa = aa.Description;
                        }
                    }
                    else
                    {
                        sa = "状态未知";
                    }
                }
                return sa;
            }
            catch
            {
                return "状态未知";
            }

        }

        public enum AGVStatus
        {
            /// <summary>
            /// 1 任务完成
            /// </summary>
            [Description("任务完成")]
            TaskCompleted = 1,
            /// <summary>
            /// 2 任务执行中 
            /// </summary>
            [Description("任务执行中")]
            ExecutingTask = 2,

            /// <summary>
            /// 3 任务异常
            /// </summary>
            [Description("任务异常")]
            AbnormalTask = 3,
            /// <summary>
            /// 4 任务空闲
            /// </summary>
            [Description("任务空闲")]
            IdleTask = 4,

            /// <summary>
            /// 5 机器人暂停
            /// </summary>
            [Description("机器人暂停")]
            RobotStopped = 5,
            /// <summary>
            /// 6 举升货架状态 
            /// </summary>
            [Description("举升货架状态")]
            LiftingShelfStatus = 6,

            /// <summary>
            /// 7 充电状态
            /// </summary>
            [Description("充电状态")]
            ChargingStatus = 7,
            /// <summary>
            /// 8 弧线行走中
            /// </summary>
            [Description("弧线行走中")]
            BatteryArcingInProgress = 8,

            /// <summary>
            /// 9 充满维护
            /// </summary>
            [Description("充满维护")]
            MaintenanceMode = 9,
            /// <summary>
            /// 11 背货未识别
            /// </summary>
            [Description("背货未识别")]
            CarriedNotRecognized = 11,

            /// <summary>
            ///12 货架偏角过大
            /// </summary>
            [Description("货架偏角过大")]
            ExcessiveShelfAngleDivergence = 12,
            /// <summary>
            /// 13 运动库异常
            /// </summary>
            [Description("运动库异常")]
            MotionException = 13,

            /// <summary>
            /// 14 货码无法识别
            /// </summary>
            [Description("货码无法识别")]
            UnableRecogniseCode = 14,

            /// <summary>
            /// 15 货码不匹配 
            /// </summary>
            [Description("货码不匹配")]
            ProductCodeMismatch = 15,

            /// <summary>
            /// 16 举升异常
            /// </summary>
            [Description("举升异常")]
            LiftAbnormal = 16,

            /// <summary>
            /// 17 充电桩异常
            /// </summary>
            [Description("充电桩异常")]
            ChargingPostAbnormal = 17,

            /// <summary>
            /// 18 电量无增加
            /// </summary>
            [Description("电量无增加")]
            NoIncreaseCurrent = 18,

            /// <summary>
            /// 20 充电指令角度错误
            /// </summary>
            [Description("充电指令角度错误")]
            AngleErrorChargingDirective = 20,

            /// <summary>
            /// 21 平台下发指令错误
            /// </summary>
            [Description("平台下发指令错误")]
            PlatformDecentralisationDirectiveError = 21,

            /// <summary>
            /// 23 外力下放
            /// </summary>
            [Description("外力下放")]
            ExternalForceUnloading = 23,

            /// <summary>
            /// 24 货架位置偏移
            /// </summary>
            [Description("货架位置偏移")]
            MisalignedShelf = 24,

            /// <summary>
            /// 25 小车不在锁定区
            /// </summary>
            [Description("小车不在锁定区")]
            TrolleyNotDesignatedZone = 25,

            /// <summary>
            /// 26 下放重试失败
            /// </summary>
            [Description("下放重试失败")]
            DecentralisationFailed = 26,

            /// <summary>
            /// 27 货架摆歪
            /// </summary>
            [Description("货架摆歪")]
            UnevenShelf = 27,

            /// <summary>
            /// 28 举升电池电量太低
            /// </summary>
            [Description("举升电池电量太低")]
            LiftBatteryCurrentLow = 28,

            /// <summary>
            /// 29 后退角度偏大
            /// </summary>
            [Description("后退角度偏大")]
            WideReversingAngle = 29,

            /// <summary>
            /// 30 未背货架举升
            /// </summary>
            [Description("未背货架举升")]
            NoRackDetected = 30,

            /// <summary>
            /// 31 区域锁定失败
            /// </summary>
            [Description("区域锁定失败")]
            FailedLockZone = 31,

            /// <summary>
            /// 33 旋转申请暂时失败
            /// </summary>
            [Description("旋转申请暂时失败")]
            RotationRequestTempFailed = 33,

            /// <summary>
            /// 34 地图切换点地码未识别
            /// </summary>
            [Description("地图切换点地码未识别")]
            UnableRecogniseCoordinatesSwitchMaps = 34,
            /// <summary>
            /// 151 地图切换点地码未识别
            /// </summary>
            [Description("任务屏蔽平台告警状态")]
            Alarmstatusofthetaskmaskingplatform = 151,
            /// <summary>
            /// 34 地图切换点地码未识别
            /// </summary>
            [Description("待机模式中")]
            Standbymode = 246,

        }
    }
}