using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace DotnetCore.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class MapController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IActionResult Side()
        {
            return View();
        }
    }
}