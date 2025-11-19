using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Commands;
using MyApp.Application.Quiries;
using MyApp.Application.Quiries.Employees;
using MyApp.Core.Entities;
using MyApp.Core.Enums;

namespace MyApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeLeavesController(ISender sender) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> AddEmployeeLeaveAsync([FromBody] EmployeeLeaveEntity EmployeeLeave)
        {
            var result = await sender.Send(new AddEmployeeLeaveCommand(EmployeeLeave));
            return Ok(result);
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetLeavesByEmployeeId(Guid employeeId)
        {
            var result = await sender.Send(new GetLeavesByEmployeeIdQuery(employeeId));

            if (result == null )
                return NotFound($"No leaves found for Employee ID: {employeeId}");

            return Ok(result);
        }


        [HttpPut("{leaveId}/status")]
        public async Task<IActionResult> UpdateLeaveStatus(Guid leaveId, [FromBody] EmployeeLeaveStatus request)
        {
            var result = await sender.Send(new UpdateLeaveStatusCommand(leaveId, request));
            return Ok(result);
        }


    }
}
