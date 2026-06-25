using Eventify_Tutorial_Series.Application.Abstractions.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eventify_Tutorial_Series.Infrastructure.Services
{
    public class FileService : IFileService
    {
        public async Task SaveTextAsync(string text, string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path))
                    throw new ArgumentException(nameof(path));

                await File.WriteAllTextAsync(text, path); //verilen text'i belirtilen filePath'e kaydedecek, if'e girmezse
            }
            catch (Exception ex)
            {
               Console.WriteLine("Error saving text to file: " + ex.Message);
            }
        }
    }
}
