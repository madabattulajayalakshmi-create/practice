using MediatR;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Commands
{
    public record ArchiveEmailCommand(Guid EmailId) : IRequest<bool>;

    public class ArchiveEmailCommandHandler(IEmailRepository emailRepository)
        : IRequestHandler<ArchiveEmailCommand, bool>
    {
        public async Task<bool> Handle(ArchiveEmailCommand request, CancellationToken cancellationToken)
        {
            await emailRepository.ArchiveAsync(request.EmailId);
            return true;
        }
    }

}
