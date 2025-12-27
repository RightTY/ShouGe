using Dapper;
using DotnetCore.Models;
using DotnetCore.Models.Facebook;
using DotnetCore.System;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DotnetCore.BLL.Login
{
    /// <summary>
    /// FacebookLoginBLL
    /// </summary>
    public class FacebookLoginBLL
    {
        /// <summary>
        /// sqlConStr
        /// </summary>
        private readonly Facebook _facebook;
        /// <summary>
        /// 回傳訊息
        /// </summary>
        private readonly ResultModel<string> _resultModel = new ResultModel<string>();
        /// <summary>
        /// 
        /// </summary>
        public readonly IHttpClientFactory _httpClientFactory;
        /// <summary>
        /// 連接字串
        /// </summary>
        private readonly string sqlConStr;

        /// <summary>
        /// 建構函式
        /// </summary>
        /// <param name="settings">Configuration設定檔</param>
        /// <param name="resultModel">回傳訊息</param>
        /// <param name="httpClientFactory"></param>
        public FacebookLoginBLL(IOptions<SystemSettingModel> settings, ResultModel<string> resultModel, IHttpClientFactory httpClientFactory)
        {
            _facebook = settings.Value.Facebook;
            _resultModel = resultModel;
            _httpClientFactory = httpClientFactory;
            sqlConStr = settings.Value.DB.MSSQL.ConnectionStrings.DefaultConnection;
        }
        /// <summary>
        /// Facebook登入
        /// </summary>
        /// <returns></returns>
        public ResultModel<string> FacebookLogin()
        {
            FacebookLoginProjectSetting FacebookSetting;
            //如果以後有多個Facebook登入 所需判斷
            if (true)
            {
                FacebookSetting = _facebook.FacebookLogin.RightTY;
                FacebookSetting.Oauth.State = "123";
            }

            _resultModel.Data =
                FacebookSetting.Oauth.OauthUri + "?" +
                "client_id=" + FacebookSetting.ClientId + "&" +
                "redirect_uri=" + FacebookSetting.Oauth.RedirectUri + "&" +
                "state=" + FacebookSetting.Oauth.State + "&" +
                "scope=" + FacebookSetting.Oauth.Scope;
            _resultModel.IsSuccess = true;
            _resultModel.Message = "Success";
            return _resultModel;
        }

        /// <summary>
        /// 取得Facebook會員資料
        /// </summary>
        /// <param name="facebookOauth"></param>
        /// <returns></returns>
        public async Task<Models.DB.Profile> GetFacebookAccount(FacebookOauthModel facebookOauth)
        {
            FacebookLoginProjectSetting facebookSetting = new FacebookLoginProjectSetting();

            if (true)
            {
                facebookSetting = _facebook.FacebookLogin.RightTY;
            }

            FacebookTokenModel facebookTokenModel = GetFacebookAccountToken(facebookOauth, facebookSetting);
            HttpClientHelper<FacebookProfile> httpClientHelper = new HttpClientHelper<FacebookProfile>(_httpClientFactory);
            string Uri = facebookSetting.Me.MeUri.ToString() + "?fields=id,name,email,birthday&access_token=" + facebookTokenModel.Access_Token;
            FacebookProfile facebookProfile = httpClientHelper.SendAsync(HttpMethod.Get, Uri);
            Models.DB.Profile profile = await UpdateDB(facebookProfile);
            return profile;
        }

        /// <summary>
        /// 取得facebook會員Access_Token
        /// </summary>
        /// <param name="facebookOauth">FacebookOauthModel</param>
        /// <param name="facebookSetting">facebookSetting</param>
        /// <returns></returns>
        public FacebookTokenModel GetFacebookAccountToken(FacebookOauthModel facebookOauth, FacebookLoginProjectSetting facebookSetting)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>()
            {
                {"client_id",facebookSetting.ClientId},
                {"redirect_uri",facebookSetting.Token.RedirectUri.ToString()},
                {"client_secret",facebookSetting.ClientSecret},
                {"code",facebookOauth.Code }
            };

            HttpClientHelper<FacebookTokenModel> httpClientHelper = new HttpClientHelper<FacebookTokenModel>(_httpClientFactory);
            FacebookTokenModel facebookTokenModel = httpClientHelper.SendAsync(HttpMethod.Get, facebookSetting.Token.TokenUri.ToString(), dic);
            return facebookTokenModel;
        }
        /// <summary>
        /// UpdateDB(FB)
        /// </summary>
        /// <param name="facebookProfile"></param>
        public async Task<Models.DB.Profile> UpdateDB(FacebookProfile facebookProfile)
        {
            DapperHelper dapperHelper = new DapperHelper(sqlConStr);
            Models.DB.Profile profile = new Models.DB.Profile();

            DateTime now = DateTime.Now;
            string storedProcedure = "[dbo].[AccountAdd]";

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@LineName", DBNull.Value, DbType.String, ParameterDirection.Input);
            parameters.Add("@LineID", DBNull.Value, DbType.String, ParameterDirection.Input);
            parameters.Add("@FBName", facebookProfile.Name, DbType.String, ParameterDirection.Input);
            parameters.Add("@FBID", facebookProfile.Id, DbType.String, ParameterDirection.Input);
            parameters.Add("@ID", Helper.GetId(), DbType.String, ParameterDirection.Input);
            parameters.Add("@NickName", facebookProfile.Name, DbType.String, ParameterDirection.Input);
            parameters.Add("@ResultMessage", dbType: DbType.String, direction: ParameterDirection.Output, size: 8000);
            parameters.Add("@Result", dbType: DbType.Int32, direction: ParameterDirection.Output);

            profile = (await dapperHelper.QueryAsync<Models.DB.Profile>(storedProcedure, parameters, commandType: CommandType.StoredProcedure)).SingleOrDefault();

            string ResultMessage = parameters.Get<string>("@ResultMessage");
            int? Result = parameters.Get<int?>("@Result");

            if (Result != null)
            {
                if (Result == 50001)
                {
                    return await UpdateDB(facebookProfile);
                }
                if (Result == 50003)
                {
                    storedProcedure = "[dbo].[GetProfile]";
                    parameters = new DynamicParameters();
                    parameters.Add("@LineID", DBNull.Value, DbType.String, ParameterDirection.Input);
                    parameters.Add("@FBID", facebookProfile.Id, DbType.String, ParameterDirection.Input);
                    profile = (await dapperHelper.QueryAsync<Models.DB.Profile>(storedProcedure, parameters, commandType: CommandType.StoredProcedure)).Single();
                    profile.LoginTime = now;
                    return profile;
                }
            }
            profile.LoginTime = now;
            return profile;
        }
    }
}
