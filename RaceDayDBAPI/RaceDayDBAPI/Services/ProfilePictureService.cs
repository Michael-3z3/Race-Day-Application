using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using RaceDayDBAPI.Interfaces;

namespace RaceDayDBAPI.Services
{
    public class ProfilePictureService : IProfilePictureService
    {
        private readonly BlobContainerClient _containerClient;

        public ProfilePictureService(IConfiguration configuration)
        {
            string? connectionString = configuration["AzureStorage:ConnectionString"];
            string? containerName = configuration["AzureStorage:ContainerName"];

            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(containerName))
            {
                throw new InvalidOperationException("Azure storage settings are missing.");
            }

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = blobServiceClient.GetBlobContainerClient(containerName);
        }

        public async Task<string> UploadProfilePictureAsync(int participantId, IFormFile picture)
        {
            await _containerClient.CreateIfNotExistsAsync();

            string fileExtension = Path.GetExtension(picture.FileName).ToLowerInvariant();
            string blobName = $"participants/{participantId}/{Guid.NewGuid():N}{fileExtension}";
            BlobClient blobClient = _containerClient.GetBlobClient(blobName);

            await using Stream pictureStream = picture.OpenReadStream();
            BlobUploadOptions uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = picture.ContentType
                }
            };

            await blobClient.UploadAsync(pictureStream, uploadOptions);
            return blobName;
        }

        public async Task<BlobDownloadResult?> DownloadProfilePictureAsync(string blobName)
        {
            BlobClient blobClient = _containerClient.GetBlobClient(blobName);
            Response<bool> existsResponse = await blobClient.ExistsAsync();
            if (!existsResponse.Value)
            {
                return null;
            }

            Response<BlobDownloadResult> response = await blobClient.DownloadContentAsync();
            return response.Value;
        }

        public async Task DeleteProfilePictureAsync(string? blobName)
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
