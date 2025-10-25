    using EquipmentAccounting.Core.Entities;
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace EquipmentAccounting.Core.Context
    {
        public class AppDbContext : DbContext
        {
           
            public DbSet<Category> Categories { get; set; }
            public DbSet<Equipment> Equipment { get; set; }
            public DbSet<Location> Locations { get; set; }
            public DbSet<ResponsiblePerson> ResponsiblePersons { get; set; }
            public DbSet<User> Users { get; set; }

            // строка подключения передаётся в конструктор
            private readonly string _connectionString;

            public AppDbContext(string? connectionString = null)
            {
                _connectionString = connectionString
                    ?? "Server=(localdb)\\MSSQLLocalDB;Database=EquipmentAccountingDb;Trusted_Connection=True;MultipleActiveResultSets=true";
            }

            protected override void OnConfiguring(DbContextOptionsBuilder options)
            {
                if (!options.IsConfigured)
                    options.UseSqlServer(_connectionString);
            }
        }
    }
