using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotnetCore.Controllers
{
    public class ImageController : Controller
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="formData"></param>
        [HttpPost]
        public async void ImageCovert(Imagedata formData)
        {
            foreach (IFormFile file in formData.file)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    using (Image image = Image.FromStream(memoryStream))
                    {

                    }
                }
            }
        }
    }

    public class Imagedata
    {
        public List<IFormFile> file { get; set; }
    }
}