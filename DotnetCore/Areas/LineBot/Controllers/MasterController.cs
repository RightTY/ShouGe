using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using isRock.LineBot;
using DotnetCore.Areas.LineBot.BLL;
using System.Text.RegularExpressions;
using DotnetCore.System;
using Microsoft.Extensions.Options;

namespace DotnetCore.Areas.LineBot.Controllers
{
    /// <summary>
    /// LineBot範例程式
    /// </summary>
    [Area("LineBot")]
    [Route("LineBot/[controller]")]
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
        /// POST: api/Master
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


        //// GET: api/Master
        //[HttpGet]
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        //// GET: api/Master/5
        //[HttpGet("{id}", Name = "Get")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// PUT: api/Master/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE: api/ApiWithActions/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
