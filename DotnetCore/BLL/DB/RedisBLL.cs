using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetCore.System;
using Microsoft.Extensions.Caching.Redis;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace DotnetCore.BLL.DB
{
    /// <summary>
    /// 
    /// </summary>
    public class RedisBLL
    {
        ConnectionMultiplexer _redis;
        IDatabase _database;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public RedisBLL(IOptions<SystemSettingModel> settings)
        {
            _redis = ConnectionMultiplexer.Connect(settings.Value.Redis.Connection);
            _database = _redis.GetDatabase();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void Test(Models.DB.Profile data)
        {
            _database.ListRightPush("AccountLogin", JsonConvert.SerializeObject(data));
        }
    }
}
