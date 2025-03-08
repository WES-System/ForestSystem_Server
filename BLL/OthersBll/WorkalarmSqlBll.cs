using DAL;
using Model;
using Newtonsoft.Json;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
	public class WorkalarmSqlBll
	{
		#region 增
		/// <summary>
		/// 单次增加
		/// </summary>
		/// <param name="alarm"></param>
		public void CreateAlarm(string name, int rank, string alarm)
		{
			new WorkalarmSqlDal().Insert(new workalarm
			{
				name = name,
				rank = rank,
				alarm = alarm,
				issolve = false,
				starttime = DateTime.Now,
				endtime = DateTime.Now
			});
		}

		#endregion

		#region 删
		/// <summary>
		/// 删除已解决的告警
		/// </summary>
		public void DeleteIsalarm()
		{
			new WorkalarmSqlDal().DeleteDBobj("workalarm", "issolve", true);
		}
		#endregion

		#region 改
		/// <summary>
		/// 修改告警状态
		/// </summary>
		/// <param name="name">当前工作位名称</param>
		/// <param name="issolve">完成状态</param>
		/// <param name="endtime">更改时间</param>
		public void UpdateAlarmState(string name, bool issolve, DateTime endtime)
		{
			Dictionary<string, object> dc = new Dictionary<string, object>();
			dc.Add("issolve", issolve);
			dc.Add("endtime", endtime);

			new WorkalarmSqlDal().UpdateDBobj(dc, "workalarm", "name", name);
		}
		#endregion

		#region 查
		/// <summary>
		/// 查询整张表
		/// </summary>
		/// <returns></returns>
		public List<workalarm> QueryAllAlarm()
		{
			List<workalarm> wList = new WorkalarmSqlDal().Query();
			return wList;
		}
		/// <summary>
		/// 按工作位名称查询未解决的告警
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		public List<workalarm> QueryNameAlarm(string name)
		{
			Expressionable<workalarm> exp = new Expressionable<workalarm>();
			exp.And(o => o.name == name);
			exp.And(o => o.issolve == false);
			var wList = new WorkalarmSqlDal().QueryDBobj(exp);
			return wList;
		}
		#endregion

	}
}
