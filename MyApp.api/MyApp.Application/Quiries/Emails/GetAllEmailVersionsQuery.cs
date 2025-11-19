using MediatR;
using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Emails
{

    public record GetAllEmailVersionsQuery() : IRequest<IEnumerable<EmailTemplateVersion>>;
}
