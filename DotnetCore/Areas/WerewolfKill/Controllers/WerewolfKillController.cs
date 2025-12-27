using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace DotnetCore.Areas.WerewolfKill.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Area("WerewolfKill")]
    public class WerewolfKillController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }
    }
}