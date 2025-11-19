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
    public record AddEmailCommand(AddEmailDto EmailDto) : IRequest<EmailMessage>;

    public class AddEmailCommandHandler(IEmailRepository emailRepository)
    : IRequestHandler<AddEmailCommand, EmailMessage>
    {
        public async Task<EmailMessage> Handle(AddEmailCommand request, CancellationToken cancellationToken)
        {
            var dto = request.EmailDto;

            var email = new EmailMessage
            {
                Id = Guid.NewGuid(),
                From = dto.From,
                To = dto.To,
                Cc = dto.Cc,
                Header = dto.Header,
                Content = dto.Content,
                SentDate = DateTime.UtcNow,
                Status = "Sent",
                Attributes = (dto.Attributes ?? new List<EmailAttributeDto>())
    .Select(a => new EmailAttribute
    {
        Id = Guid.NewGuid(),
        Key = a.Key,
        Value = a.Value
    }).ToList(),

                Attachments = (dto.Attachments ?? new List<AttachmentDto>())
    .Select(att => new Attachment
    {
        Id = Guid.NewGuid(),
        FileName = att.FileName,
        FileContent = att.FileContent
    }).ToList()

            };

            await emailRepository.AddAsync(email);
            return email;
        }
    }
}
