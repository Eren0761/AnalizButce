using Microsoft.AspNetCore.Http;
using System.IO;
using System.Linq;

namespace AnalizButce.Helpers
{
    public static class FileHelper
    {
        public static bool IsValidImage(IFormFile file, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (file.Length > 2 * 1024 * 1024)
            {
                errorMessage = "Profil fotoğrafı boyutu en fazla 2 MB olmalıdır.";
                return false;
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                errorMessage = "Sadece geçerli bir resim dosyası (.jpg, .jpeg, .png, .gif) yükleyin.";
                return false;
            }

            using (var stream = file.OpenReadStream())
            {
                byte[] header = new byte[4];
                if (stream.Read(header, 0, 4) < 4)
                {
                    errorMessage = "Bozuk veya geçersiz dosya.";
                    return false;
                }

                bool isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                bool isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
                bool isGif = header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38;

                if (!isJpeg && !isPng && !isGif)
                {
                    errorMessage = "Dosya uzantısı resim yapılmış sahte bir dosya yükleyemezsiniz.";
                    return false;
                }
            }

            return true;
        }
    }
}