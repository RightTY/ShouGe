using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetCore.Models.DB
{
    /// <summary>
    /// 測試DBModel
    /// </summary>
    public class TestDBModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class Profile
    {
        /// <summary>
        /// _Id
        /// </summary>
        [BsonId]
        public ObjectId Id { get; set; }
        /// <summary>
        /// LineId
        /// </summary>
        [BsonElement("lineId")]
        public string LineId { get; set; }
        /// <summary>
        /// LineName
        /// </summary>
        [BsonElement("lineName")]
        public string LineName { get; set; }
        /// <summary>
        /// FBID
        /// </summary>
        [BsonElement("fbid")]
        public string FBID { get; set; }
        /// <summary>
        /// FBName
        /// </summary>
        [BsonElement("fbName")]
        public string FBName { get; set; }
        /// <summary>
        /// NickName
        /// </summary>
        [BsonElement("nickName")]
        public string NickName { get; set; }
        /// <summary>
        /// ID
        /// </summary>
        [BsonElement("id")]
        public string ID { get; set; }
        /// <summary>
        /// 登入時間
        /// </summary>
        [BsonElement("loginTime")]
        public DateTime LoginTime { get; set; }

    }
}
