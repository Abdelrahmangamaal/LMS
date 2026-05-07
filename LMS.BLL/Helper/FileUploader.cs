using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.BLL.Helper
{
    public static class FileUploader
    {
        public static async Task<string> UploadAsync(IFormFile file, string folder)
        {
            // 1 ) Get directory
            string directory = Directory.GetCurrentDirectory() +"/wwwroot/"+folder ;
            
            // 2 ) get file name
            string fileName = Guid.NewGuid() + Path.GetFileName(file.FileName);
           
            // 3 ) get final Path 
            string path = Path.Combine(directory, fileName);
            
            // 4 ) save file to the path 
            using(var stream = new FileStream(path,FileMode.Create))
            {
              await  file.CopyToAsync(stream);
            }
            return fileName;
        }
    }
}
