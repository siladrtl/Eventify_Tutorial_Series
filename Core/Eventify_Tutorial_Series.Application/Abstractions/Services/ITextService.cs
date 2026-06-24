using Eventify_Tutorial_Series.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eventify_Tutorial_Series.Application.Abstractions.Services
{
    public interface ITextService
    {
        string FormatTextForEvent(IEnumerable<EventDTO> eventItems); //metot imzası, geriye string türünde bir değer döndüren bir metot, metot adı FormatTextForEvent ve parametre olarak IEnumerable<EventDTO> türünde eventItems alacak, verilen eventItems'ı belirli bir formatta string'e dönüştürecek
    }
}
