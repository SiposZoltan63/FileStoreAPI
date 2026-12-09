using FileStore.Models;
using FileStore.Services.Interfaces;


namespace FileStore.Services
{
    public class FileStore : IFileStore
    {
        private readonly FilestoreContext _context;
        private readonly MemoryStream _memoryStream;
        public FileStore(FilestoreContext context, MemoryStream memoryStream)
        {
            _context = context;
            _memoryStream = memoryStream;
        }

        public async Task<object> DownloadAsync(Guid id)
        {

            try
            {
                var file = await _context.Files.FindAsync(id);
                if (file is null)
                {
                    return new { message = "Nincs ilyen fájl" };
                }
                return file;
            }
            catch (Exception ex)
            {
                return new { message = ex };
                
            }
        }

        public async Task<object> UploadAsync(IFormFile formfile)
        {
            try
            {
                if (formfile != null || formfile.Length != 0)
                {
                    await formfile.CopyToAsync(_memoryStream);

                    var file = new Models.File
                    {
                        Id = Guid.NewGuid(),
                        FileData = _memoryStream.ToArray(),
                        FileName = formfile.FileName,
                        ContentType = formfile.ContentType,
                        RegTime = DateTime.Now
                    };
                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();

                    return new { message = "Sikeres felvétel." };
                }
                return new { message = "Nincs vagy üres halmazz" };
            }
            catch (Exception ex)
            {

                return new { message = ex.Message };
            }
        }
    }
}
