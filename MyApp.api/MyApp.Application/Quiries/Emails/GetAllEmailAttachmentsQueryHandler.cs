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
    public class GetAllEmailAttachmentsQueryHandler(IEmailRepository emailRepository)
       : IRequestHandler<GetAllEmailAttachmentsQuery, IEnumerable<Attachment>>
    {
        public async Task<IEnumerable<Attachment>> Handle(GetAllEmailAttachmentsQuery request, CancellationToken cancellationToken)
        {
            return await emailRepository.GetAllEmailAttachmentsAsync();
        }
    }
}
