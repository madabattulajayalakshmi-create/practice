using MediatR;
using MyApp.Application.Quiries.Employees;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Emails
{
    public class GetAllEmailVersionsQueryHandler(IEmailRepository emailRepository)
        : IRequestHandler<GetAllEmailVersionsQuery, IEnumerable<EmailTemplateVersion>>
    {
        public async Task<IEnumerable<EmailTemplateVersion>> Handle(GetAllEmailVersionsQuery request, CancellationToken cancellationToken)
        {
            return await emailRepository.GetAllEmailVersionsAsync();
        }
    }
}
