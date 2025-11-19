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


    public record AddTemplateCommand(EmailTemplateDto EmailTemplateDto) : IRequest<EmailTemplate>;


    public class AddTemplateCommandHandler(IEmailRepository emailRepository, IPublisher mediator)
        : IRequestHandler<AddTemplateCommand, EmailTemplate>
    {
        public async Task<EmailTemplate> Handle(AddTemplateCommand request, CancellationToken cancellationToken)

        {
            var dto = request.EmailTemplateDto;


            var template = new EmailTemplate
            {
                Id = Guid.NewGuid(),
                Name = dto.Name,
                Subject = dto.Subject,
                Body = dto.Body

            };

            await emailRepository.AddTemplateAsync(template);
            return template;
        }
    }
}
