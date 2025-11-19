using MediatR;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Commands;
using MyApp.Application.Common;
using MyApp.Application.Employees.Commands;
using MyApp.Application.Quiries.Employees;
using MyApp.Core.DTOs.Employee;
using MyApp.Core.Entities;
using MyApp.Core.Enums;


namespace MyApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class EmployeesController: ControllerBase
    {

        private readonly ISender _sender;

        private readonly ILogger<EmployeesController> _logger;

        private readonly Dispatcher _dispatcher;

        public EmployeesController(ISender sender, ILogger<EmployeesController> logger, Dispatcher dispatcher)
        
        {
            _sender = sender;

            _logger = logger;

            _dispatcher = dispatcher;
        }



        [HttpPost("")]
        public async Task<IActionResult> AddEmployeeAsync([FromBody] AddEmployeeDto employee)
        {
            var command = new AddEmployeeCommand(employee);
            var result = await _dispatcher.DispatchAsync(command);
            return Ok(result); // returns the created EmployeeEntity

        }

        [HttpGet("")]
        public async Task<IActionResult> GetAllEmployeesAsync()
        {
            _logger.LogError("GetAllEmployeesAsync called");

            var result = await _sender.Send(new GetAllEmployeesQuery());
            return Ok(result);
        }

        [HttpGet("{employeeId}")]
        public async Task<IActionResult> GetEmployeeByIdAsync([FromRoute] Guid employeeId)
        {
            _logger.LogInformation("GetEmployeeByIdAsync called with ID: {Id}", employeeId);

            var result = await _sender.Send(new GetEmployeeByIdQuery(employeeId));
            return Ok(result);
        }

        [HttpGet("by-name/{name}")]
        public async Task<IActionResult> GetByName(string name)
        {
            var employee = await _sender.Send(new GetEmployeeByNameQuery(name));
            if (employee == null)
                return NotFound($"Employee with name '{name}' not found.");

            return Ok(employee);
        }


        [HttpGet("by-phone/{phone}")]
        public async Task<IActionResult> GetByPhone(string phone)
        {
            var employee = await _sender.Send(new GetEmployeeByPhoneQuery(phone));
            if (employee == null)
                return NotFound($"Employee with name '{phone}' not found.");

            return Ok(employee);
        }

        [HttpGet("by-status/{status}")]
        public async Task<IActionResult> GetByStatus(string status)
        {
            var result = await _sender.Send(new GetEmployeeByStatusQuery(status));
            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [HttpPut("{employeeId}")]
        public async Task<IActionResult> UpdateEmployeeAsync([FromRoute] Guid employeeId, [FromBody] Employee employee)
        {
            var result = await _sender.Send(new UpdateEmployeeCommand(employeeId, employee));
            return Ok(result);
        }

        [HttpPut("status/{employeeId}")]
        public async Task<IActionResult> UpdateEmployeeStatusAsync([FromRoute] Guid employeeId, [FromBody] EmployeeStatus employeeStatus)
        {
            var result = await _sender.Send(new UpdateEmployeeStatusCommand(employeeId, employeeStatus));
            if (result == null) return NotFound("no user found");

            return Ok(result);
        }

        [HttpDelete("{employeeId}")]
        public async Task<IActionResult> DeleteEmployeeAsync([FromRoute] Guid employeeId)
        {
            var command = new DeleteEmployeeCommand(employeeId);
            var result = await _dispatcher.DispatchAsync(command);
            if (!result) return NotFound();
            return Ok("Employee deleted successfully.");

        }
    }


}
