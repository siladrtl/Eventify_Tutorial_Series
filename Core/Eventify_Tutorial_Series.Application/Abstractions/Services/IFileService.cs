using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eventify_Tutorial_Series.Application.Abstractions.Services
{
    public interface IFileService
    {
        Task SaveTextAsync(string text, string filePath); //metot imzası, geriye değer döndürmeyen bir metot, asenkron olarak çalışacak, metot adı SaveTextAsync ve parametre olarak string türünde text ve string türünde filePath alacak, verilen text'i belirtilen filePath'e kaydedecek
    }
}
