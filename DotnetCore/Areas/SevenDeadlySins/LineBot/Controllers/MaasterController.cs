using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using DotnetCore.Areas.SevenDeadlySins.LineBot.BLL;
using DotnetCore.System;
using isRock.LineBot;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DotnetCore.Areas.SevenDeadlySins.LineBot.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Area("SevenDeadlySins")]
    [Route("SevenDeadlySins/LineBot/[controller]")]
    [EnableCors]
    [ApiController]
    public class MasterController : ControllerBase
    {
        private readonly IOptions<SystemSettingModel> _settings;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public MasterController(IOptions<SystemSettingModel> settings)
        {
            _settings = settings;
        }


        /// <summary>
        /// POST: SevenDeadlySins/LineBot/Master
        /// </summary>
        /// <param name="postData"></param>
        [HttpPost]
        public IActionResult Post([FromBody]object postData)
        {

            try
            {
                ReceivedMessage receievedMessage = Utility.Parsing(postData.ToString());
                foreach (Event @event in receievedMessage.events)
                {
                    string type = @event.message.type;
                    LinebotReply linebotReply = new LinebotReply(_settings);
                    switch (type)
                    {
                        case "text":
                            Regex regex = new Regex(@"^#");
                            if (regex.IsMatch(@event.message.text))
                            {
                                linebotReply.Text(@event);
                            }
                            break;

                        case "sticker":
                            //linebotReply.Sticker(@event);
                            break;

                        case "image":
                            linebotReply.Image(@event);
                            break;
                            
                        default:
                            break;
                    }
                }
                //回覆API OK
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}