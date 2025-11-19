using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    // Domain/Interfaces/ICompanyRepository.cs
    public interface ICompanyRepository
    {
        Task<Company?> GetByIdAsync(int id);
        Task<List<Company>> GetAllAsync();
        Task AddAsync(Company company);
        Task UpdateAsync(Company company);
        Task DeleteAsync(Company company);

        Task AddManagerAsync(Manager manager);
        Task<Company?> GetCompanyWithManagersAsync(int id);


        Task<List<Manager>> GetAllManagerAsync();
    }
}
