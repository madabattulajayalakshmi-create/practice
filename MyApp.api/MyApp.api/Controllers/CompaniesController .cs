using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common;
using MyApp.Application.Companies;
using MyApp.Application.Companies.Commands;
using MyApp.Application.Companies.Handlers;
using MyApp.Application.Companies.Queries;
using MyApp.Application.Quiries;
using MyApp.Core.DTOs;
using MyApp.Core.Entities;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly Dispatcher _dispatcher;

        public CompanyController(Dispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCompanyCommand command)
        {
            await _dispatcher.DispatchAsync(command);
            return Ok("Company created");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _dispatcher.DispatchAsync(new GetCompanyByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }



        // Controllers/CompanyController.cs
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCompanyDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var command = new UpdateCompanyCommand(dto);
            await _dispatcher.DispatchAsync(command);
            return Ok("Company updated successfully.");
        }


        // Controllers/CompanyController.cs
        [HttpPatch("{id}")]
        public async Task<IActionResult> Patch(int id, [FromBody] PatchCompanyDto dto)
        {
            if (id != dto.Id)
                return BadRequest("ID mismatch");

            var command = new PatchCompanyCommand(dto);
            await _dispatcher.DispatchAsync(command);
            return Ok("Company patched successfully.");
        }





        // Controllers/CompanyController.cs
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteCompanyCommand(id);
            await _dispatcher.DispatchAsync(command);
            return Ok("Company deleted successfully.");
        }

        // GET: api/company
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllCompanyQuery();
            var companies = await _dispatcher.DispatchAsync(query);
            return Ok(companies);
        }

        // CompanyManagerApi/Controllers/CompanyController.cs
        [HttpPost("with-manager")]
        public async Task<IActionResult> CreateWithManager([FromBody] CreateCompanyWithManagerDto dto)
        {
            var command = new CreateCompanyWithManagerCommand(dto);
            await _dispatcher.DispatchAsync(command);
            return Ok("Company and Manager created successfully.");
        }

        [HttpGet("manager")]
        public async Task<IActionResult> GetAllManagers()
        {
            var query = new GetAllManagersQuery();
            var result = await _dispatcher.DispatchAsync(query);
            return Ok(result);
        }




        [HttpPost("manager")]
        public async Task<IActionResult> Create([FromBody] CreateManagerDto dto)
        {
            var command = new CreateManagerCommand(dto);
            await _dispatcher.DispatchAsync(command);
            return Ok("Manager created successfully.");
        }


    }


}
