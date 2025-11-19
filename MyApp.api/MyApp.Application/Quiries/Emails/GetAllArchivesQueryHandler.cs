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
    public class GetAllArchivesQueryHandler(IEmailRepository emailRepository)
        : IRequestHandler<GetAllArchivesQuery, IEnumerable<EmailArchive>>
    {
        public async Task<IEnumerable<EmailArchive>> Handle(GetAllArchivesQuery request, CancellationToken cancellationToken)
        {
            return await emailRepository.GeAllArchiveDetailsAsync();
        }
    } 
}
