using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Commands;
using MyApp.Application.Quiries;
using MyApp.Application.Quiries.Samples;
using MyApp.Core.DTOs.Samples;
using MyApp.Shared.Shared.Dispatching;
using MyApp.Shared.Shared.Interfaces;

namespace MyApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController : ControllerBase
    {
  

        private readonly IQueryDispatcher _queryDispatcher;
        private readonly ICommandDispatcher _commandDispatcher;



        public SampleController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
        {
            _commandDispatcher = commandDispatcher;

            _queryDispatcher = queryDispatcher;

        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AddSampleDto dto)
        {
            var command = new AddSampleCommand(dto);
            var result = await _commandDispatcher.Dispatch(command);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var sample = await _queryDispatcher.Dispatch(new GetSampleByIdQuery(id));
            return sample is null ? NotFound() : Ok(sample);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSampleDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID in URL and body do not match.");

            try
            {
                var updatedSample = await _commandDispatcher.Dispatch(new UpdateSampleCommand(dto));
                return Ok(updatedSample);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }



    }
}
