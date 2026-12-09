using FileStore.Models;
using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;

namespace FileStore.Controllers
{
    [Microsoft.AspNetCore.Components.Route("files")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IFileStore _fileStore;

        public FilesController(IFileStore fileStore)
        {
            _fileStore = fileStore;
        }

        [RequestSizeLimit(1_100_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 1_100_000_000)]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _fileStore.UploadAsync(formFile);

            if (up is null)
            {
                return StatusCode(404, up);
            }

            return StatusCode(201, up);
        }
        [HttpGet("dowload")]
        public async Task<IActionResult> Download(Guid id)
        {
            var down = await _fileStore.DownloadAsync(id) as Models.File;
            if (down is null)
            {
                return StatusCode(404,down);
            }
            return File(down.FileData!,down.ContentType!,down.FileName);
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var up = await _fileStore.UploadAsync(formFile);

            if (up is null)
            {
                return StatusCode(404, up);
            }

            return StatusCode(201, up);
        }
        [HttpDelete("Delete")]
        [HttpGet("AllGet")]
    }
}
