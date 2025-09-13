using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AlnaseejErp.Shared.BaseController;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using AlnaseejErp.Shared.Enum;

namespace AlnaseejErp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class FileManagerController : AlnaseejErpController
    {
        private readonly IHostingEnvironment hostingEnvironment;
        const String folderName = "Files";
        readonly String folderPath = Path.Combine(Directory.GetCurrentDirectory(), folderName);
        public FileManagerController(IHostingEnvironment environment)
        {
            hostingEnvironment = environment;
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
        }
        [HttpPost("FileUploader")]
        public async Task<IActionResult> UploadAttachment( IFormFile file)
        {
            if (file !=null)
            {
                var uniqueFileName = GetUniqueFileName(file.FileName);
                string fullPath = string.Empty;
                using (var fileContentStream = new MemoryStream())
                {
                    await file.CopyToAsync(fileContentStream);
                     fullPath = Path.Combine(folderPath, uniqueFileName);
                    await System.IO.File.WriteAllBytesAsync(fullPath, fileContentStream.ToArray());
                }
                return Success(fullPath);
            }

            return Error((int)ErrorMessages.Ivalid_file_Attachment, 404);

        }

        [HttpGet("{filename}", Name = "myFile")]
        public async Task<IActionResult> Get([FromRoute] String filename)
        {
            var filePath = Path.Combine(folderPath, filename);
            if (System.IO.File.Exists(filePath))
            {
                return File(await System.IO.File.ReadAllBytesAsync(filePath), "application/octet-stream", filename);
            }
            return NotFound();
        }
        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }

        

    }
}
