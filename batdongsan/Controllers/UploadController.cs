using Core.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace batdongsan.Controllers
{
    public class UploadController : Controller
    {
        readonly IConfiguration _configuration;
        private readonly IImageServices _imageServices;
        private readonly ILogger<UploadController> _logger;

        public UploadController(IConfiguration configuration,
            IImageServices imageServices,
            ILogger<UploadController> logger
        )
        {
            _logger = logger;
            _configuration = configuration;
            _imageServices = imageServices;
        }

        [HttpPost]
        public IActionResult UploadFileByForm(IList<IFormFile> file)
        {
            List<Image> lstImage = new List<Image>();
            IEnumerable<Image> lstSaved = null;
            if (file?.Count > 0)
            {
                foreach (var item in file)
                {
                    try
                    {
                        var fileName = Path.GetFileName(item.FileName);

                        var myUniqueFileName = Convert.ToString(Guid.NewGuid());

                        //Getting file Extension
                        var fileExtension = Path.GetExtension(fileName);

                        // concatenating  FileName + FileExtension
                        var newFileName = String.Concat(myUniqueFileName, fileExtension);

                        var direct = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Upload", "Posts");

                        if(!Directory.Exists(direct))
                        {
                            Directory.CreateDirectory(direct);
                        }


                        // Combines two strings into a path.
                        var filepath = new PhysicalFileProvider(direct).Root + $@"\{newFileName}";
                        var contentRoot = _configuration.GetValue<string>(WebHostDefaults.ContentRootKey);

                        var path = "\\" + Path.Combine("Upload", "Posts", $@"{newFileName}");
                        using (FileStream fs = new FileStream(filepath, FileMode.Create))
                        {
                            item.CopyTo(fs);
                        }

                        var res = new Image
                        {
                            Name = newFileName,
                            Link = filepath,
                            Url = path,
                        };
                        lstImage.Add(res);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("UploadFileByForm error", ex);
                    }
                }
                lstSaved = _imageServices.Create(lstImage);
            }
            return Json(lstSaved);
        }

        [HttpPost]
        public IActionResult UploadImageCkediter(IList<IFormFile> upload)
        {
            Image image = new Image();
            if (upload.Count == 1)
            {
                var item = upload.First();
                var fileName = Path.GetFileName(item.FileName);

                var myUniqueFileName = Convert.ToString(Guid.NewGuid());

                //Getting file Extension
                var fileExtension = Path.GetExtension(fileName);

                // concatenating  FileName + FileExtension
                var newFileName = String.Concat(myUniqueFileName, fileExtension.ToLower());

                // Combines two strings into a path.
                var direct = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Upload", "News");

                if (!Directory.Exists(direct))
                    Directory.CreateDirectory(direct);
                var filepath = new PhysicalFileProvider(direct).Root + $@"/{newFileName}";
                var contentRoot = _configuration.GetValue<string>(WebHostDefaults.ContentRootKey);

                var path = "\\" + Path.Combine("" ,"Upload", "News", $@"{newFileName}");
                using (FileStream fs = new FileStream(filepath, FileMode.Create))
                {
                    item.CopyTo(fs);
                }

                image = new Image
                {
                    Name = newFileName,
                    Link = filepath,
                    Url = path,
                };

                _imageServices.Create(image);
            }
            return Json(new { url = image.Url });
        }
    }
}
