using Microsoft.EntityFrameworkCore;
using MyApp.Core.Entities;
using MyApp.Core.Interfaces;
using MyApp.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyApp.Infrastructure.Repositories
{

    public class SampleRepository : ISampleRepository
    {
        private readonly AppDbContext _context;

        public SampleRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Sample?> GetByIdAsync(int id) =>
            await _context.Samples.Include(s => s.Versions).FirstOrDefaultAsync(s => s.Id == id);

        public async Task<List<Sample>> GetAllAsync() =>
            await _context.Samples.Include(s => s.Versions).ToListAsync();

        public async Task AddAsync(Sample sample)
        {
            _context.Samples.Add(sample);
            await _context.SaveChangesAsync();
        }


        public async Task UpdateAsync(Sample sample)
        {
            _context.Samples.Update(sample);
            await _context.SaveChangesAsync();
        }
    }
}
