using MediatR;
using MyApp.Core.DTOs.Email;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Commands
{

    public record PatchEmailMessageCommand(Guid EmailMessageId, PatchEmailMessageDto EmailMessageDto)
    : IRequest<EmailMessage>;

    public class UpdateEmailMessageCommandHandler : IRequestHandler<PatchEmailMessageCommand, EmailMessage>
    {
        private readonly IEmailRepository _repository;

        public UpdateEmailMessageCommandHandler(IEmailRepository repository)
        {
            _repository = repository;
        }

        public async Task<EmailMessage> Handle(PatchEmailMessageCommand request, CancellationToken cancellationToken)
        {
            var existing = await _repository.GetByIdAsync(request.EmailMessageId);
            if (existing is null)
                throw new KeyNotFoundException($"EmailMessage with ID {request.EmailMessageId} not found.");

            var dto = request.EmailMessageDto;

            existing.From = dto.From;
            existing.To = dto.To;
            existing.Cc = dto.Cc;
            existing.Header = dto.Header;
            existing.Content = dto.Content;
           
            existing.Status = dto.Status;
            existing.TemplateId = dto.TemplateId;

            await _repository.UpdateAsync(existing);
            return existing;
        }
    }

}

