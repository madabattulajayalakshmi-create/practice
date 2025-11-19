using MyApp.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Core.Interfaces
{
    public interface ISampleRepository
    {
        Task UpdateAsync(Sample sample);
        Task<Sample?> GetByIdAsync(int id);
        Task<List<Sample>> GetAllAsync();
        Task AddAsync(Sample sample);
    }

}
