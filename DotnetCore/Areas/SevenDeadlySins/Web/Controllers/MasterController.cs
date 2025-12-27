using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DotnetCore.Areas.SevenDeadlySins.Web.BLL;
using DotnetCore.Areas.SevenDeadlySins.Web.Model;
using DotnetCore.BLL.DB;
using DotnetCore.Models;
using DotnetCore.System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DotnetCore.Areas.SevenDeadlySins.Web.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    [Area("SevenDeadlySins")]
    [Controller]
    public class MasterController : Controller
    {
        private readonly IOptions<SystemSettingModel> _settings;
        private ResultModel<List<GulidModel>> result = new ResultModel<List<GulidModel>>();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="settings"></param>
        public MasterController(IOptions<SystemSettingModel> settings)
        {
            _settings = settings;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View("../../Web/Views/Master/Index");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public ResultModel<List<GulidModel>> GetGuild()
        {
            try
            {
                BLL.BLL bll = new BLL.BLL(_settings);
                result = bll.GetGuild();
            }
            catch(Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.ToString();
            }
            return result;
        }
    }
}