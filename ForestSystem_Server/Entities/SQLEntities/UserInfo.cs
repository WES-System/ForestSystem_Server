using ForestSystem_Server.Dao;
using FreeSql.DataAnnotations;

namespace ForestSystem_Server.Entities
{
    /// <summary>
    /// 用户信息表
    /// </summary>
    [Index("Name", "Name", true)]
    public class UserInfo
    {
        /// <summary>
        /// 账号
        /// </summary>
        [Column(IsPrimary = true)]
        public string Name { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 所属场景
        /// </summary>
        public string ScenarioCode { get; set; }
        /// <summary>
        /// 部门
        /// </summary>
        public string Department { get; set; }
        /// <summary>
        /// 角色 管理员/工程师/操作员
        /// </summary>
        public string Role { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }
        /// <summary>
        /// 是否使用
        /// </summary>
        public bool Enable { get; set; }
    }
}
