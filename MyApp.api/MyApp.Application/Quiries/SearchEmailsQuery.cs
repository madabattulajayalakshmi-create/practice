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
    public record SearchEmailsQuery(
      string? Sender,
      string? Receiver,
      string? Content,
      string? AttachmentName,
      string? AttributeKey,
      string? AttributeValue,
      int Page = 1,
      int PageSize = 20
  ) : IRequest<List<EmailMessage>>;
    public class SearchEmailsQueryHandler(IEmailRepository emailRepository)
    : IRequestHandler<SearchEmailsQuery, List<EmailMessage>>
    {
        public async Task<List<EmailMessage>> Handle(SearchEmailsQuery request, CancellationToken cancellationToken)
        {
            return await emailRepository.SearchAsync(
                request.Sender,
                request.Receiver,
                request.Content,
                request.AttachmentName,
                request.AttributeKey,
                request.AttributeValue,
                request.Page,
                request.PageSize);
        }
    }

}
