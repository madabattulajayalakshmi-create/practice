using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Emails
{
    public class GetEmailTemplateVersionsQueryHandler(IEmailRepository emailRepository)
        : IRequestHandler<GetAllEmailVersionsAsync, EmailTemplateVersion?>
    {
        public async Task<EmailTemplateVersion?> Handle(GetAllEmailVersionsAsync request, CancellationToken cancellationToken)
        {
            return await emailRepository.GetEmailTemplateVersionsAsync(request.EmailId);
        }
    }
}
