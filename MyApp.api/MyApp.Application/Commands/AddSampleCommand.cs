using MediatR;
using MyApp.Core.DTOs.Samples;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Application.Commands
{
    public record AddSampleCommand(AddSampleDto SampleDto) : IRequest<Sample>;
    public class AddSampleCommandHandler(ISampleRepository sampleRepository, IPublisher mediator)
        : IRequestHandler<AddSampleCommand, Sample>
    {
        public async Task<Sample> Handle(AddSampleCommand request, CancellationToken cancellationToken)
        {
            var dto = request.SampleDto;

            var sample = new Sample
            {
                Name = dto.Name
            };

            await sampleRepository.AddAsync(sample);
            return sample;
        }
    }
}
