using Microsoft.AspNetCore.Http;
using ProblemSolvingPlatform.API.Base;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProblemSolvingPlatform.BLL.Services;

public class FileService
{
    
    public static async Task<string?> SaveImageAndGetURL(IFormFile? imageFile)
{
    if (imageFile == null)
        return null;
    string imagesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images");
    if (!Directory.Exists(imagesFolder))
        Directory.CreateDirectory(imagesFolder);
    string fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
    string fullPath = Path.Combine(imagesFolder, fileName);
    using (var stream = new FileStream(fullPath, FileMode.Create))
    {
        await imageFile.CopyToAsync(stream);
    }
    string relativeUrl = $"/images/{fileName}";
    return relativeUrl;
}

}
