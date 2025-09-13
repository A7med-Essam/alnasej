using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace WebApplication1.BL.Helper
{
    public static class UploadHelper
    {
        public static async Task Upload(IFormFile file)
        {
            if (file.Length > 0)
            {
                var path = Directory.GetCurrentDirectory() + "/FileManager/" + Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                using FileStream stream = new(path, FileMode.Create);
                await file.CopyToAsync(stream);
            }
        }
    }
}
