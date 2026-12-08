using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using RaceDayDBAPI.Interfaces;

namespace RaceDayDBAPI.Services
{
    public class EventBannerService : IEventBannerService
    {
        private readonly BlobContainerClient _containerClient;

        public EventBannerService(IConfiguration configuration)
        {
            string? connectionString = configuration["AzureStorage:ConnectionString"];
            string? containerName = configuration["AzureStorage:ContainerName"];

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Azure storage connection string is missing.");
            }

            if (string.IsNullOrWhiteSpace(containerName))
            {
                throw new InvalidOperationException("Azure storage container name is missing.");
            }

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }

        public async Task<string> UploadBannerAsync(int eventId, IFormFile bannerImage)
        {
            await _containerClient.CreateIfNotExistsAsync();

            string fileExtension = Path.GetExtension(bannerImage.FileName).ToLowerInvariant();
            string blobName = $"events/{eventId}/{Guid.NewGuid():N}{fileExtension}";
            BlobClient blobClient = _containerClient.GetBlobClient(blobName);

            await using Stream fileStream = bannerImage.OpenReadStream();
            BlobUploadOptions uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = bannerImage.ContentType
                }
            };

            await blobClient.UploadAsync(fileStream, uploadOptions);
            return blobName;
        }

        public async Task<BlobDownloadResult?> DownloadBannerAsync(string blobName)
        {
            BlobClient blobClient = _containerClient.GetBlobClient(blobName);
            Response<bool> existsResponse = await blobClient.ExistsAsync();

            if (!existsResponse.Value)
            {
                return null;
            }

            Response<BlobDownloadResult> downloadResponse =
                await blobClient.DownloadContentAsync();

            return downloadResponse.Value;
        }

        public async Task DeleteBannerAsync(string? blobName)
        {
            if (string.IsNullOrWhiteSpace(blobName))
            {
                return;
            }

            BlobClient blobClient = _containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }
    }
}
