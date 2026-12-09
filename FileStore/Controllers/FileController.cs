using FileStore.Models;
using FileStore.Services;
using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
        [HttpPut("UpdateFile")]
        public async Task<IActionResult> UpdateFile([FromQuery] Guid id, [FromBody] UpdateFile updatefile)
        {
            var filestore = await _fileStore.FileStore.FirstOrDefaultAsync(u => u.Id == id);
            if (filestore is not null)
            {
                FileStore.FileName = updatefile.Name;
                FileStore.FileData = updatefile.FileData;
                await _fileStore.SaveChangesAsync();
                return StatusCode(200, new { message = "Frissítve" });
            }
            return StatusCode(400, new { message = "Nincs találat", result = filestore });
        }
        [HttpDelete("DeleteFile")]
        public async Task<IActionResult> DeleteFile([FromQuery]Guid id)
        {
            var down = await _fileStore.DownloadAsync(id);
            if (down is null)
            {
                _fileStore.Remove(FileStore);
                await _fileStore.SaveChangesAsync();
                return StatusCode(200,new { message = "Sikeres törlés" });
            }
            return StatusCode(400, new {message = "Sikertelen törlés" });
        }
        [HttpGet("allget")]
        public async Task<IActionResult> allget()
        {
            var filestore = await _fileStore.File.ToListAsync();
            if (filestore is not null)
            {
                return StatusCode(201, new { message = "Lekérdezve", result = filestore });
            }
            return StatusCode(400, new { message = "Hiba", result = filestore });
        }
    }
}
