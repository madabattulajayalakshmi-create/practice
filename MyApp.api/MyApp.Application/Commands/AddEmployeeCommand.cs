using MediatR;
using MyApp.Core.DTOs.Employee;
using MyApp.Core.Entities;
using MyApp.Core.Enums;
using MyApp.Core.Interfaces;

namespace MyApp.Application.Commands
{
  
    
    public record AddEmployeeCommand(AddEmployeeDto EmployeeDto) : IRequest<EmployeeEntity>;


    public class AddEmployeeCommandHandler(IEmployeeRepository employeeRepository, IPublisher mediator)
        : IRequestHandler<AddEmployeeCommand, EmployeeEntity>
    {
        public async Task<EmployeeEntity> Handle(AddEmployeeCommand request, CancellationToken cancellationToken)
       
        {
            var dto = request.EmployeeDto;


            var employee = new EmployeeEntity
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
                
            };

            var user = await employeeRepository.AddEmployeeAsync(employee);
            return user;
        }
    } 
}
