using Microsoft.AspNetCore.Http;

namespace HomeDirectAPI.Models
{
    public class UploadFileDto
    {
        public IFormFile File { get; set; } = null!;
    }
}
