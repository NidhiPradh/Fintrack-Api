using FinTrack.API.IService;
using System.ComponentModel.DataAnnotations;

namespace FinTrack.API.Services
{
    public class FileStorageService : IFileStorageService
    {
        private const long MaxBytes = 2 * 1024 * 1024; // 2 MB
        private static readonly string[] AllowedExt = { ".jpg", ".jpeg", ".png", ".webp" };
        private const string Folder = "uploads/profiles";
        private readonly string _root;

        public FileStorageService(IWebHostEnvironment env)
        {
            // Works even if the wwwroot folder doesn't exist yet
            var webRoot = env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot");
            _root = webRoot;
        }

        public async Task<string> SaveProfileImageAsync(IFormFile file, CancellationToken ct = default)
        {
            if (file.Length == 0 || file.Length > MaxBytes)
                throw new ValidationException("Profile image must be between 1 byte and 2 MB.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExt.Contains(ext))
                throw new ValidationException("Only .jpg, .jpeg, .png and .webp images are allowed.");

            if (!await HasValidSignatureAsync(file, ct))
                throw new ValidationException("File content is not a valid image.");

            var dir = Path.Combine(_root, Folder);
            Directory.CreateDirectory(dir);

            // Never use the client's file name: random name prevents overwrite and path traversal
            var fileName = $"{Guid.NewGuid():N}{ext}";
            await using var stream = new FileStream(Path.Combine(dir, fileName), FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return $"{Folder}/{fileName}";
        }

        //public void Delete(string? relativePath)
        //{
        //    if (string.IsNullOrWhiteSpace(relativePath)) return;
        //    var full = Path.GetFullPath(Path.Combine(_root, relativePath));
        //    if (full.StartsWith(Path.GetFullPath(_root)) && File.Exists(full))
        //        File.Delete(full);
        //}

        // Checks magic bytes so a renamed .exe/.html can't pass as an image
        private static async Task<bool> HasValidSignatureAsync(IFormFile file, CancellationToken ct)
        {
            var h = new byte[12];
            await using var s = file.OpenReadStream();
            if (await s.ReadAsync(h, 0, h.Length, ct) < 12) return false;

            bool jpg = h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF;
            bool png = h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47;
            bool webp = h[0] == 0x52 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x46
                     && h[8] == 0x57 && h[9] == 0x45 && h[10] == 0x42 && h[11] == 0x50;
            return jpg || png || webp;
        }
    }
}
