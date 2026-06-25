using Eventify_Tutorial_Series.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eventify_Tutorial_Series.Application.Abstractions.Services.Concrete
{
    public class ExportService
    {
        private readonly ITextService _textService;
        private readonly IFileService _fileService; // field, sınıfın her yerinden erişilebilen, kalıcı değişkenler
        

        public ExportService(ITextService textService, IFileService fileService,) //sınıf oluşturulurken çalışır, beni oluşturmak istiyorsan IFileService ve ITextService türünde parametreler vermelisin, bu parametreleri _fileService ve _textService alanlarına atar
        {
            //metotlar hazırda bekliyor, ben ExportService sınıfı oluşturulurken IFileService ve ITextService türünde parametreler alacak ve bu parametreleri _fileService ve _textService alanlarına atayacak
            _textService = textService;
            _fileService = fileService;
        }
        public async Task ExportEventAsync(IEnumerable<EventDTO> eventItems, string path)
        {
            var formattedText = _textService.FormatTextForEvent(eventItems);
            await _fileService.SaveTextAsync(formattedText, path);
        }

    }
}
