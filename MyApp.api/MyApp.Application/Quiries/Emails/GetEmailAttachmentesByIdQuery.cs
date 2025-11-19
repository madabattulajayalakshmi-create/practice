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



    public record GetEmailAttachmentesByIdQuery(Guid EmailId) : IRequest<Attachment>;

    public class GetEmailAttachmentesByIdQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetEmailAttachmentesByIdQuery, Attachment>
    {
        public async Task<Attachment> Handle(GetEmailAttachmentesByIdQuery request, CancellationToken cancellationToken)
        {
            var email = await emailRepository.GetEmailAttachmentesByIdAsync(request.EmailId);
            return email!;
        }


    }
}
