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
    public class LocationService
    {
        private readonly AppDbContext _context;

        public LocationService(AppDbContext context)
        {
            _context = context;
        }

        // 📦 Получить все местоположения
        public async Task<List<Location>> GetAllAsync()
        {
            return await _context.Locations
                .AsNoTracking()
                .ToListAsync();
        }

        // ➕ Добавить новое местоположение
        public async Task AddAsync(Location location)
        {
            _context.Locations.Add(location);
            await _context.SaveChangesAsync();
        }

        // ✏️ Обновить существующее местоположение
        public async Task UpdateAsync(Location location)
        {
            var existing = await _context.Locations.FindAsync(location.Id);
            if (existing == null)
                throw new InvalidOperationException($"Location with ID {location.Id} not found.");

            _context.Entry(existing).CurrentValues.SetValues(location);
            await _context.SaveChangesAsync();
        }

        // ❌ Удалить местоположение
        public async Task DeleteAsync(int id)
        {
            var person = await _context.ResponsiblePersons.FindAsync(id);
            if (person != null)
            {
                _context.ResponsiblePersons.Remove(person);
                await _context.SaveChangesAsync();
            }
        }
    }
}
