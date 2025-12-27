using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using System.Data;

namespace DotnetCore.BLL
{
    /// <summary>
    /// 
    /// </summary>
    public class DapperHelper
    {
        private string _sqlConStr;
        /// <summary>
        /// 建構函式
        /// </summary>
        /// <param name="sqlConStr">連接字串</param>
        public DapperHelper(string sqlConStr)
        {
            _sqlConStr = sqlConStr;
        }

        /// <summary>
        /// ExecuteAsync
        /// </summary>
        /// <param name="sqlstr"></param>
        /// <param name="param"></param>
        /// <param name="transaction"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public async Task<int> ExecuteAsync(string sqlstr, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.Text)
        {
            int Low = 0;
            using (SqlConnection cn = new SqlConnection(_sqlConStr))
            {
                Low =await cn.ExecuteAsync(sqlstr, param, transaction, commandTimeout, commandType);
            }
            return Low;
        }

        /// <summary>
        /// ExecuteAsync
        /// </summary>
        /// <param name="sqlstr"></param>
        /// <param name="param"></param>
        /// <param name="transaction"></param>
        /// <param name="commandTimeout"></param>
        /// <param name="commandType"></param>
        /// <returns></returns>
        public async Task<List<T>> QueryAsync<T>(string sqlstr, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = CommandType.Text)
        {
            List<T> data = null;
            using (SqlConnection cn = new SqlConnection(_sqlConStr))
            {
                data =(await cn.QueryAsync<T>(sqlstr, param,transaction: transaction,commandTimeout: commandTimeout,commandType: commandType)).ToList();
            }
            return data;
        }
    }
}
