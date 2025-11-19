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
    public class GetAllEmailTemplateQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetAllEmailTemplateQuery, IEnumerable<EmailTemplate>>
    {
        public async Task<IEnumerable<EmailTemplate>> Handle(GetAllEmailTemplateQuery request, CancellationToken cancellationToken)
        {
            return await emailRepository.GetAllEmailTemplateAsync();
        }
    }
}
