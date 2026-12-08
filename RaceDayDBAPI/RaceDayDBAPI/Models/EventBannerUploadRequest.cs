using Microsoft.AspNetCore.Http;

namespace RaceDayDBAPI.Models
{
    public class EventBannerUploadRequest
    {
        public IFormFile? BannerImage { get; set; }
    }
}
