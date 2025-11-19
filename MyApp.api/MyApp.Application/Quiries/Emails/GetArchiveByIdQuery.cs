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
    public record GetArchiveByIdQuery(Guid EmailId) : IRequest<EmailArchive>;

    public class GetArchiveByIdQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetArchiveByIdQuery, EmailArchive>
    {
        public async Task<EmailArchive> Handle(GetArchiveByIdQuery request, CancellationToken cancellationToken)
        {
            var email = await emailRepository.GetArchiveByIdAsync(request.EmailId);
            return email!;
        }
    }


}
