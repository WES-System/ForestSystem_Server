using ForestSystem_Server.Entities;
using ForestSystem_Server.Dao;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ForestSystem_Server.Helper;

namespace ForestSystem_Server.Service
{
    /// <summary>
    /// 算法模块
    /// </summary>
    public class AlgorithmHelper
    {
        public static AlgorithmHelper Instance = new AlgorithmHelper();

        /// <summary>
        /// 根据工作台方向与货架需求面的方向 输出 货架方向
        /// </summary>
        /// <param name="TargetDir">工作台方向</param>
        /// <param name="ShelfDir">需求货架方向-根据货架贴码方向，配置中设置的统一朝向作为作业面1面；LCM:（1面-0°，3面-180°）</param>
        /// <returns></returns>
        public string GetShelfDir(string TargetDir = "0", string ShelfDir = "0")
        {
            try
            {
                int argetDir = Convert.ToInt32(TargetDir);
                int shelfDir = Convert.ToInt32(ShelfDir);
                int resDir = 0;
                if (TargetDir == "180")
                {
                    resDir = argetDir - shelfDir;//3面发0；1面发180
                }
                else if (TargetDir == "0")
                {
                    resDir = (argetDir + shelfDir);//3面发180；1面发0
                }
                else if (TargetDir == "90")
                {
                    resDir = argetDir - shelfDir;//3面发-90；1面发90
                }
                else if (TargetDir == "-90")
                {
                    resDir = shelfDir + argetDir;//3面发90；1面发-90
                }
                return resDir.ToString();
            }
            catch (Exception ex)
            {
                LoggerHelper.Error($"计算下发 AGV任务 出货架方向异常! TargetDir={TargetDir}，异常信息:{ex.Message}！");
            }
            return TargetDir;
        }

    }
}
