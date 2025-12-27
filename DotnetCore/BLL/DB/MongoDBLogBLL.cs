using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetCore.BLL.DB
{
    /// <summary>
    /// 
    /// </summary>
    public class MongoDBLogBLL
    {
        MongoClient _client;
        IMongoDatabase _db;
        FilterDefinitionBuilder<Models.DB.Profile> _Filter;

        /// <summary>
        /// 
        /// </summary>
        public MongoDBLogBLL()
        {
            _client = new MongoClient("mongodb://localhost:27017");
            _db = _client.GetDatabase("test");
            _Filter = Builders<Models.DB.Profile>.Filter;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Models.DB.Profile> GetAccountLoginData()
        {
            return _db.GetCollection<Models.DB.Profile>("test").Find(_Filter.Empty).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void CreateUser(Models.DB.Profile data)
        {
           _db.GetCollection<Models.DB.Profile>("test").InsertOne(data);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public void RemoveUser(Models.DB.Profile data)
        {
           DeleteResult a= _db.GetCollection<Models.DB.Profile>("test").DeleteOne(
                //_Filter.Eq(a => a.LineId, data.LineId) &
                _Filter.Eq(a => a.LoginTime, data.LoginTime)
            );
        }



        //public bool UpdateUser(ObjectId id, Models.DB.Profile user)
        //{
        //    user.Id = id;
        //    var res = Query<Models.DB.Profile>.EQ(u => u.Id, id);
        //    var operation = Update<Models.DB.Profile>.Replace(user);
        //    var result = _db.GetCollection<Models.DB.Profile>("Users").Update(res, operation);
        //    return !result.HasLastErrorMessage;
        //}
        //public bool RemoveUser(ObjectId id)
        //{
        //    var res = Query<Models.DB.Profile>.EQ(e => e.Id, id);
        //    var operation = _db.GetCollection<Models.DB.Profile>("Users").Remove(res);
        //    return !operation.HasLastErrorMessage;
        //}
    }
}
