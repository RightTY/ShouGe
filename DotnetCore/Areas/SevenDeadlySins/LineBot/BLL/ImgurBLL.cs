using DotnetCore.Models.Imgur;
using DotnetCore.System;
using Imgur.API.Models.Impl;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DotnetCore.Areas.SevenDeadlySins.LineBot.BLL
{
    /// <summary>
    /// 
    /// </summary>
    public class ImgurBLL : ImgurBase
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public ImgurBLL(IOptions<SystemSettingModel> settings)
        {
            SetCLIENT_ID("1d2f853ffff03d3");
            SetCLIENT_SECRET("4eb5196454ca6b5c33bf9360480728e1fb146f44");
            SetImgurClient();
            SetOAuth2Token("d8d258bb47455c5fc4db04dfef461cb8b01a4858");
            SetImageEndpoint();
            SetAlbumId("ZrrbmVO");
        }
    }
}
