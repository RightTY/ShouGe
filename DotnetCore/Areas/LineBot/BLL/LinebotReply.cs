using isRock.LineBot;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DotnetCore.Areas.LineBot.Models;
using Microsoft.Extensions.Options;
using DotnetCore.System;
using Dapper;
using MySql.Data.MySqlClient;
using System;
using System.Text;

namespace DotnetCore.Areas.LineBot.BLL
{
    /// <summary>
    /// 
    /// </summary>
    public class LinebotReply
    {
        /// <summary>
        /// 
        /// </summary>
        string ChannelAccessToken = "9qh8XrL3CTQRscFbEiLgn6VVF5yc7wZ3RD8AIOCDNnClRkG0aCVWME62puIekaDljC6WSekhE290B02riYsBtkm6cbzhrablbi91E2cfyKCi//mr3nBzuMfhkB8zXKc6L5zqSact4nvpEACZdC6DjQdB04t89/1O/w1cDnyilFU=";
        /// <summary>
        /// 
        /// </summary>
        private readonly IOptions<SystemSettingModel> _settings;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public LinebotReply(IOptions<SystemSettingModel> settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eventData"></param>
        public void Text(Event eventData)
        {
            string replyMessage = string.Empty;
            Regex regexAdd = new Regex("^#\u65b0\u589e\u95dc\u9375\u8a5e");//新增關鍵詞
            Regex regexEdit = new Regex("^#\u4fee\u6539\u95dc\u9375\u8a5e");//修改關鍵詞
            Regex regexDelete = new Regex("^#\u522a\u9664\u95dc\u9375\u8a5e");//刪除關鍵詞
            Regex regexCheckIn = new Regex("^#\u5831\u5230");//報到
            Regex regexSelectAccount = new Regex("^#\u8ab0\u662f");//誰是

            if (regexCheckIn.IsMatch(eventData.message.text))
            {
                replyMessage = CheckIn(eventData);
            }
            else if (regexSelectAccount.IsMatch(eventData.message.text))
            {
                replyMessage = SelectAccount(eventData);
            }
            else if (regexAdd.IsMatch(eventData.message.text))
            {
                replyMessage = AddKeyNarrative(eventData);
            }
            else if (regexEdit.IsMatch(eventData.message.text))
            {
                replyMessage = EditKeyNarrative(eventData);
            }
            else if (regexDelete.IsMatch(eventData.message.text))
            {
                replyMessage = DeleteKeyNarrative(eventData);
            }
            else
            {
                replyMessage = GetKeyNarrative(eventData);
            }

            if (string.IsNullOrWhiteSpace(replyMessage))
            {
                replyMessage = "錯誤的關鍵詞";
            }
            string replyToken = eventData.replyToken;
            //回覆訊息
            Utility.ReplyMessage(replyToken, replyMessage, ChannelAccessToken);
        }

        #region --關鍵詞--
        /// <summary>
        /// 查詢關鍵詞
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public string GetKeyNarrative(Event eventData)
        {
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.WerewolfKillConnection))
            {
                string str = "GetKeyNarrative";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Noun", eventData.message.text.Replace("#", string.Empty), dbType: DbType.String);
                parameters.Add("@Narrative", DBNull.Value, dbType: DbType.String, ParameterDirection.Output);
                conn.Query<string>(str, parameters, commandType: CommandType.StoredProcedure).SingleOrDefault();
                string Narrative = parameters.Get<string>("@Narrative");
                return Narrative;
            }
        }

        /// <summary>
        /// 新增關鍵詞
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public string AddKeyNarrative(Event eventData)
        {
            string text = eventData.message.text.Replace("#新增關鍵詞", string.Empty);
            string[] data = text.Split('|');
            if (data.Length != 2)
            {
                return "格式錯誤";
            }
            string Noun = data[0];
            string Narrative = data[1];
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.WerewolfKillConnection))
            {
                string str = "AddKeyNarrative";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Noun", Noun, dbType: DbType.String);
                parameters.Add("Narrative", Narrative, dbType: DbType.String);
                int count = conn.Execute(str, parameters, commandType: CommandType.StoredProcedure);
                if (count == 0)
                {
                    return "重複關鍵詞";
                }
                return "新增成功";
            }
        }

        /// <summary>
        /// 修改關鍵詞
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public string EditKeyNarrative(Event eventData)
        {
            string text = eventData.message.text.Replace("#修改關鍵詞", string.Empty);
            string[] data = text.Split('|');
            if (data.Length != 2)
            {
                return "格式錯誤";
            }
            string Noun = data[0];
            string Narrative = data[1];
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.WerewolfKillConnection))
            {
                string str = "EditKeyNarrative";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Noun", Noun, dbType: DbType.String);
                parameters.Add("Narrative", Narrative, dbType: DbType.String);
                parameters.Add("Code", DBNull.Value, dbType: DbType.Int32, ParameterDirection.Output);
                int count = conn.Execute(str, parameters, commandType: CommandType.StoredProcedure);
                int Code = parameters.Get<int>("Code");
                if (Code == 2)
                {
                    return "查無關鍵詞";
                }
                return count == 1 ? "修改成功" : "修改失敗";
            }
        }

        /// <summary>
        /// 刪除關鍵詞
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public string DeleteKeyNarrative(Event eventData)
        {
            string Noun = eventData.message.text.Replace("#刪除關鍵詞", string.Empty);
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.WerewolfKillConnection))
            {
                string str = "DeleteKeyNarrative";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("Noun", Noun, dbType: DbType.String);
                parameters.Add("Narrative", DBNull.Value, dbType: DbType.String, ParameterDirection.Output);
                parameters.Add("Code", DBNull.Value, dbType: DbType.Int32, ParameterDirection.Output);
                int count = conn.Execute(str, parameters, commandType: CommandType.StoredProcedure);
                string Narrative = parameters.Get<string>("Narrative");
                int Code = parameters.Get<int>("Code");
                if (Code == 2)
                {
                    return "查無關鍵詞";
                }
                return count == 1 ? "刪除成功!\n關鍵詞 : " + Noun + "\n敘述 : \n" + Narrative : "刪除失敗";
            }
        }

        #endregion

        /// <summary>
        /// 報到
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public string CheckIn(Event eventData)
        {
            string text = eventData.message.text.Replace("#報到", string.Empty);
            string[] data = text.Split('|');
            if (data.Length != 3)
            {
                return "格式錯誤";
            }
            string LineNikeName = data[0];
            string APPNikeName = data[1];
            string APPID = data[2];
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.WerewolfKillConnection))
            {
                string str = "AddAccount";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("LineID", eventData.source.userId, dbType: DbType.String);
                parameters.Add("LineNikeName", LineNikeName, dbType: DbType.String);
                parameters.Add("APPID", APPID, dbType: DbType.String);
                parameters.Add("APPNikeName", APPNikeName, dbType: DbType.String);
                int count = conn.Execute(str, parameters, commandType: CommandType.StoredProcedure);
                if (count == 0)
                {
                    return "已有此人";
                }
                return "報到成功";
            }
        }

        /// <summary>
        /// 搜尋會員
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns></returns>
        public string SelectAccount(Event eventData)
        {
            string LikeName = eventData.message.text.Replace("#誰是", string.Empty);
            using (MySqlConnection conn = new MySqlConnection(_settings.Value.DB.MySQL.ConnectionStrings.WerewolfKillConnection))
            {
                string str = "GetAccount";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("LikeName", LikeName , dbType: DbType.String);
                List<Account> accounts = conn.Query<Account>(str, parameters, commandType: CommandType.StoredProcedure).ToList();
                StringBuilder returnStr =new StringBuilder();
                returnStr.Append("結果如下 : \n");
                foreach (Account item in accounts)
                {
                    returnStr.Append("--------------------------------\n");
                    returnStr.Append("賴暱稱 : "+item.LineNikeName+"\n");
                    returnStr.Append("遊戲暱稱 : " + item.APPNikeName + "\n");
                    returnStr.Append("遊戲ID : " + item.APPID + "\n");
                }
                return returnStr.ToString();
            }
        }
        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="eventData"></param>
        //public void Sticker(Event eventData)
        //{
        //    string replyToken = eventData.replyToken;
        //    //回覆訊息
        //    Utility.ReplyStickerMessage(replyToken, 11537, 52002734, ChannelAccessToken);
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="eventData"></param>
        //public void Image(Event eventData)
        //{

        //}
    }
    class Account
    {
        /// <summary>
        /// 
        /// </summary>
        public string LineNikeName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string APPNikeName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string LineID { get; set; }
    }
}
