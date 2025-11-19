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
    public record UpdateSampleCommand(UpdateSampleDto SampleDto) : IRequest<Sample>;

    public class UpdateSampleCommandHandler : IRequestHandler<UpdateSampleCommand, Sample>
    {
        private readonly ISampleRepository _sampleRepository;

        public UpdateSampleCommandHandler(ISampleRepository sampleRepository)
        {
            _sampleRepository = sampleRepository;
        }

        public async Task<Sample> Handle(UpdateSampleCommand request, CancellationToken cancellationToken)
        {
            var dto = request.SampleDto;
            var sample = await _sampleRepository.GetByIdAsync(dto.Id);

            if (sample is null)
                throw new KeyNotFoundException($"Sample with ID {dto.Id} was not found.");

            sample.Name = dto.Name;

            await _sampleRepository.UpdateAsync(sample);
            return sample;
        }
    }
}
