using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetCore.Areas.TelegramBot.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Telegram.Bot;
using Telegram.Bot.Args;

namespace DotnetCore.Areas.TelegramBot.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Area("TelegramBot")]
    [Route("TelegramBot/[controller]")]
    [EnableCors]
    [ApiController]
    public class MasterController : ControllerBase
    {
        /// <summary>  
        /// Declare Telegrambot object  
        /// </summary>  
        private static readonly TelegramBotClient bot = new TelegramBotClient("970416937:AAHvvPYxP_OTjJCyuOCxyXGe1Hxnqc-xtKA");
        /// <summary>
        /// 
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Post([FromBody]object postData)
        {
            TelegramModle telegramModle = JsonConvert.DeserializeObject<TelegramModle>(postData.ToString());
            bot.SendTextMessageAsync(
                chatId: telegramModle.Message.Chat.Id,
                text: "你剛才說:" + telegramModle.Message.Text);
            return Ok();
        }
    }
}