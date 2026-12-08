using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;

namespace RaceDayDBAPI.Interfaces
{
    public interface IProfilePictureService
    {
        Task<string> UploadProfilePictureAsync(int participantId, IFormFile picture);
        Task<BlobDownloadResult?> DownloadProfilePictureAsync(string blobName);
        Task DeleteProfilePictureAsync(string? blobName);
    }
}
