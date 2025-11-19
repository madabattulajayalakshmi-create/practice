using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Commands;
using MyApp.Application.Quiries;
using MyApp.Application.Quiries.Emails;
using MyApp.Core.DTOs.Email;
using MyApp.Shared.Shared.Interfaces;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/emails")]
    public class EmailsController : ControllerBase
    {
        private readonly IQueryDispatcher _queryDispatcher;
        private readonly ICommandDispatcher _commandDispatcher;



        public EmailsController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
        {
            _commandDispatcher = commandDispatcher;

            _queryDispatcher = queryDispatcher;

        }
        /// <summary>
        /// Send a new email
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SendEmail([FromBody] AddEmailDto dto)
        {
            var result = await _commandDispatcher.Dispatch(new AddEmailCommand(dto));
            return CreatedAtAction(nameof(GetEmailById), new { id = result.Id }, result);

        }



        [HttpPost("/template")]
        public async Task<IActionResult> SendTemplate([FromBody] EmailTemplateDto dto)
        {
            var result = await _commandDispatcher.Dispatch(new AddTemplateCommand(dto));
            return CreatedAtAction(nameof(GetTemplateById), new { id = result.Id }, result);

        }

        /// <summary>
        /// Get email by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetEmailById(Guid id)
        {
            var result = await _queryDispatcher.Dispatch(new GetEmailByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("/archive/{id:guid}")]
        public async Task<IActionResult> GetArchiveById(Guid id)
        {
            var result = await _queryDispatcher.Dispatch(new GetArchiveByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }


        [HttpGet("/archive")]
        public async Task<IActionResult> GeAllArchiveDetails()
        {
            var result = await _queryDispatcher.Dispatch(new GetAllArchivesQuery());
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("/template/{id:guid}")]
        public async Task<IActionResult> GetTemplateById(Guid id)
        {
            //  var result = await mediator.Send(new GetEmailTemplateByIdQuery(id));
            return null;
        }







        [HttpGet("/attribute/{id:guid}")]
        public async Task<IActionResult> GetEmailAttributesByIdAsync(Guid id)
        {
            var result = await _queryDispatcher.Dispatch(new GetEmailAttributesByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }


        [HttpGet("/template")]
        public async Task<IActionResult> GetAllEmailTemplate()
        {
            var result = await _queryDispatcher.Dispatch(new GetAllEmailTemplateQuery());
            return result is null ? NotFound() : Ok(result);
        }


        [HttpGet("/attribute")]
        public async Task<IActionResult> GetAllEmailAttributesAsync()
        {
            var result = await _queryDispatcher.Dispatch(new GetAllEmailAttributesQuery());
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("/version/{id:guid}")]
        public async Task<IActionResult> GetEmailTemplateVersion(Guid id)
        {
            var result = await _queryDispatcher.Dispatch(new GetAllEmailVersionsAsync(id));
            return result is null ? NotFound() : Ok(result);
        }



        [HttpGet("/attachment/{id:guid}")]
        public async Task<IActionResult> GetEmailAttachmentesByIdAsync(Guid id)
        {
            var result = await _queryDispatcher.Dispatch(new GetEmailAttachmentesByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }




        [HttpGet("/attachment")]
        public async Task<IActionResult> GetAllEmailAttachmentsAsync()
        {
            var result = await _queryDispatcher.Dispatch(new GetAllEmailAttachmentsQuery());
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("/version")]
        public async Task<IActionResult> GetAllEmailVersionsAsync()
        {
            var result = await _queryDispatcher.Dispatch(new GetAllEmailVersionsQuery());
            return result is null ? NotFound() : Ok(result);
        }


        /// <summary>
        /// Archive an email
        /// </summary>
        [HttpPost("/archive/{id:guid}")]
        public async Task<IActionResult> ArchiveEmail(Guid id)
        {
            var success = await _queryDispatcher.Dispatch(new ArchiveEmailCommand(id));
            return success ? NoContent() : NotFound();
        }

        /// <summary>
        /// Search emails with filters
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchEmails(
            [FromQuery] string? sender,
            [FromQuery] string? receiver,
            [FromQuery] string? content,
            [FromQuery] string? attachmentName,
            [FromQuery] string? attributeKey,
            [FromQuery] string? attributeValue,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var query = new SearchEmailsQuery(sender, receiver, content, attachmentName, attributeKey, attributeValue, page, pageSize);
            var results = await _queryDispatcher.Dispatch(query);
            return Ok(results);
        }

        [HttpPatch("/email/{id}")]
        public async Task<IActionResult> Patch(Guid id, [FromBody] PatchEmailMessageDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID in URL and body do not match.");

            try
            {
                var result = await _commandDispatcher.Dispatch(new PatchEmailMessageCommand(id, dto));
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

    }
    }
