using MediatR;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Quiries.Samples
{
    public class GetSampleByIdQueryHandler(ISampleRepository repository)
          : IRequestHandler<GetSampleByIdQuery, Sample?>
    {
        public async Task<Sample?> Handle(GetSampleByIdQuery request, CancellationToken cancellationToken)
        {
            return await repository.GetByIdAsync(request.Id);
        }
    }
}
