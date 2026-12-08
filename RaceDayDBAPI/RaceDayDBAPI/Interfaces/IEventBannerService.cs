using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;

namespace RaceDayDBAPI.Interfaces
{
    public interface IEventBannerService
    {
        Task<string> UploadBannerAsync(int eventId, IFormFile bannerImage);
        Task<BlobDownloadResult?> DownloadBannerAsync(string blobName);
        Task DeleteBannerAsync(string? blobName);
    }
}
