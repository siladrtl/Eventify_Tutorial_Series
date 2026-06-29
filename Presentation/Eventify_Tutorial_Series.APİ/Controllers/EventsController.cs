using Eventify_Tutorial_Series.Application.Abstractions.Services;
using Eventify_Tutorial_Series.Application.Abstractions.Services.Concrete;
using Eventify_Tutorial_Series.Application.DTOs;
using Eventify_Tutorial_Series.Application.RequestParameters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Eventify_Tutorial_Series.APİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly ExportService _exportService;

        public EventsController(IEventService eventService, ExportService exportService)
        {
            _eventService = eventService;
            _exportService = exportService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEvents([FromQuery] Pagination pagination)
        {
            var events = await _eventService.GetAllEventsAsync(pagination);
            return Ok(events);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] CreateEventDTO createEventDTO)
        {
            await _eventService.CreateEventAsync(createEventDTO);
            return Ok();
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> ExportEvents([FromQuery] Pagination pagination, string path)
        {
            var events = await _eventService.GetAllEventsAsync(pagination);
            await _exportService.ExportEventAsync(events, path);
            return Ok();
        }

    }
}
