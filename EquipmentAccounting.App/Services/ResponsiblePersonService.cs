using EquipmentAccounting.Core.Context;
using EquipmentAccounting.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentAccounting.App.Services
{
    public class ResponsiblePersonService
    {
        private readonly AppDbContext _context;

        public ResponsiblePersonService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ResponsiblePerson>> GetAllAsync()
        {
            return await _context.ResponsiblePersons
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<ResponsiblePerson?> GetByIdAsync(int id)
        {
            return await _context.ResponsiblePersons
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(ResponsiblePerson person)
        {
            _context.ResponsiblePersons.Add(person);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ResponsiblePerson person)
        {
            _context.ResponsiblePersons.Update(person);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(ResponsiblePerson person)
        {
            _context.ResponsiblePersons.Remove(person);
            await _context.SaveChangesAsync();
        }
    }
}
