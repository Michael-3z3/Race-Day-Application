using Microsoft.AspNetCore.Http;

namespace RaceDayDBAPI.Models
{
    public class ProfilePictureUploadRequest
    {
        public IFormFile? Picture { get; set; }
    }
}
