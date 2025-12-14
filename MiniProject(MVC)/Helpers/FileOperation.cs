namespace MiniProject_MVC_.Helpers
{
    public static class FileOperation
    {
        //Helper Method
        public static async Task<string> SaveFileAsync(IFormFile file, string folderPath)
        {
            var uploadsRootFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderPath);
            if (!Directory.Exists(uploadsRootFolder))
            {
                Directory.CreateDirectory(uploadsRootFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(uploadsRootFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return uniqueFileName;
        }


        public static async void DeleteImageIsExists(string ImageUrl, IWebHostEnvironment _env)
        {

            if (!string.IsNullOrEmpty(ImageUrl))
            {
                var filePath = Path.Combine(_env.WebRootPath, "assets", "img", ImageUrl);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
        }
    }
}
