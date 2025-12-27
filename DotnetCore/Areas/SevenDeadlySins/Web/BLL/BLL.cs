using DotnetCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Options;
using DotnetCore.System;
using DotnetCore.Areas.SevenDeadlySins.Web.Model;
using MySql.Data.MySqlClient;
using System.Data;

namespace DotnetCore.Areas.SevenDeadlySins.Web.BLL
{
    /// <summary>
    /// 
    /// </summary>
    public class BLL
    {
        /// <summary>
        /// 
        /// </summary>
        private readonly IOptions<SystemSettingModel> _settings;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public BLL(IOptions<SystemSettingModel> settings)
        {
            _settings = settings;
        }
        /// <summary>
        /// 取得騎士團清單
        /// </summary>
        /// <returns></returns>
        public ResultModel<List<GulidModel>> GetGuild()
        {
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.SevenDeadlySinsConnection))
            {
                string str = "GetGuild";
                List<GulidModel> gulidModels = conn.Query<GulidModel>(str, commandType: CommandType.StoredProcedure).ToList();
                ResultModel<List<GulidModel>> result = new ResultModel<List<GulidModel>>
                {
                    IsSuccess=true,
                    Message="成功",
                    Data=gulidModels
                };
                return result;
            }
        }
    }
}
