namespace FinTrack.API.IService
{
    public interface IFileStorageService
    {
        Task<string> SaveProfileImageAsync(IFormFile file, CancellationToken ct = default);
       // void Delete(string? relativePath);

    }
}
