using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Imgur;
using Imgur.API.Authentication.Impl;
using Imgur.API.Endpoints.Impl;
using Imgur.API.Models;
using Imgur.API.Models.Impl;

namespace DotnetCore.Models.Imgur
{
    public class ImgurBase
    {
        /// <summary>
        /// 
        /// </summary>
        public ImgurClient imgurClient = null;
        /// <summary>
        /// 
        /// </summary>
        public ImageEndpoint imageEndpoint = null;
        /// <summary>
        /// 
        /// </summary>
        public IImage image = null;
        /// <summary>
        /// 
        /// </summary>
        public string albumId = null;
        /// <summary>
        /// 
        /// </summary>
        private string CLIENT_ID = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        private string CLIENT_SECRET = string.Empty;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="CLIENT_ID"></param>
        public void SetCLIENT_ID(string CLIENT_ID)
        {
            this.CLIENT_ID = CLIENT_ID;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="CLIENT_SECRET"></param>
        public void SetCLIENT_SECRET(string CLIENT_SECRET)
        {
            this.CLIENT_SECRET = CLIENT_SECRET;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="OAuth2Token"></param>
        public void SetOAuth2Token(string RefreshToken)
        {
            OAuth2Endpoint endpoint = new OAuth2Endpoint(imgurClient);
            IOAuth2Token OAuth2Token = endpoint.GetTokenByRefreshTokenAsync(RefreshToken).GetAwaiter().GetResult();
            imgurClient.SetOAuth2Token(OAuth2Token);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="albumId"></param>
        public void SetAlbumId(string albumId)
        {
            this.albumId = albumId;
        }
        /// <summary>
        /// 
        /// </summary>
        public void SetImgurClient()
        {
            imgurClient = new ImgurClient(CLIENT_ID, CLIENT_SECRET);
        }
        /// <summary>
        /// 
        /// </summary>
        public void SetImageEndpoint()
        {
            imageEndpoint = new ImageEndpoint(imgurClient);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="stream"></param>
        public IImage UploadImageStreamAsync(Stream stream)
        {
           return imageEndpoint.UploadImageStreamAsync(stream, albumId).GetAwaiter().GetResult();
        }
    }
}
