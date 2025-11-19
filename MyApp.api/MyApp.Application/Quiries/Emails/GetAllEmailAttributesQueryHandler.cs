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
    public class GetAllEmailAttributesQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetAllEmailAttributesQuery, IEnumerable<EmailAttribute>>
    {
        public async Task<IEnumerable<EmailAttribute>> Handle(GetAllEmailAttributesQuery request, CancellationToken cancellationToken)
        {
            return await emailRepository.GetAllEmailAttributesAsync();
        }
    }
}
