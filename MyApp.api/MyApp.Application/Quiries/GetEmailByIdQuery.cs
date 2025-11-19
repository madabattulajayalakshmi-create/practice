using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries
{
    public record GetEmailByIdQuery(Guid EmailId) : IRequest<EmailMessage>;

    public class GetEmailByIdQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetEmailByIdQuery, EmailMessage>
    {
        public async Task<EmailMessage> Handle(GetEmailByIdQuery request, CancellationToken cancellationToken)
        {
            var email = await emailRepository.GetByIdAsync(request.EmailId);
            return email!;
        }
    }

}
