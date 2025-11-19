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
  



    public record GetEmailAttributesByIdQuery(Guid EmailId) : IRequest<EmailAttribute>;

    public class GetEmailAttributesByIdQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetEmailAttributesByIdQuery, EmailAttribute>
    {
        public async Task<EmailAttribute> Handle(GetEmailAttributesByIdQuery request, CancellationToken cancellationToken)
        {
            var email = await emailRepository.GetEmailAttributesByIdAsync(request.EmailId);
            return email!;
        }
    }
}



