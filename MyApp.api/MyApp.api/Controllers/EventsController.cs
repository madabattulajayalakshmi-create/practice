using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common;
using MyApp.Application.Events.commands;
using MyApp.Application.Events.Queiry;
using MyApp.Application.Events.Quiries;
using MyApp.Core.DTOs.Events;
using MyApp.Core.Entities;

namespace MyApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {

        private readonly Dispatcher _dispatcher;

        public EventsController( Dispatcher dispatcher)

        {
           

            _dispatcher = dispatcher;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventDetails(int id)
        {
            var query = new GetEventDetailsQuery(id);
            var result = await _dispatcher.DispatchAsync(query);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<Event>>> GetAllEvents()
        {
            var query = new GetAllEventsQuery();
            var events = await _dispatcher.DispatchAsync(query);
            return Ok(events);
        }

        [HttpPost]
        public async Task<ActionResult<Event>> CreateEvent([FromBody] CreateEventDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new CreateEventCommand(dto);
            var createdEvent = await _dispatcher.DispatchAsync(command);

            return createdEvent; 
        }



        [HttpPost("acknowledge")]
        public async Task<IActionResult> RegisterEmployee([FromBody] RegisterEmployeeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var command = new RegisterEmployeeCommand(dto);
                var success = await _dispatcher.DispatchAsync(command);

                if (!success)
                    return Conflict("Employee is already acknowledged for this event.");

                return Ok("Employee acknowledged successfully.");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [HttpPatch("attend")]
        public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var command = new MarkAttendanceCommand(dto);

            try
            {
                var success = await _dispatcher.DispatchAsync(command);
                return Ok("Attendance marked successfully.");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }



    }
}
