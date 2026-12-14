using Application.Interfaces;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure { 
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasherService _hasher;
        private readonly IConfiguration _configuration;

        public DatabaseSeeder(
            ApplicationDbContext context,
            IPasswordHasherService hasher,
            IConfiguration configuration)
        {
            _context = context;
            _hasher = hasher;
            _configuration = configuration;
        }

        public async Task SeedAsync()
        {
            await _context.Database.MigrateAsync();

            var sysAdmins = await _context.Users
                .OfType<SysAdmin>()
                .ToListAsync();

            if (!sysAdmins.Any())
            {
                var admin = new SysAdmin
                {
                    Name = _configuration["SeedAdmin:Name"]!,
                    Email = _configuration["SeedAdmin:Email"]!,
                    IsActive = true,
                    Password = _hasher.Hash(
                        _configuration["SeedAdmin:Password"]!)
                };

                _context.Users.Add(admin);

                await _context.SaveChangesAsync();
            }
            else
            {
                var inactiveAdmins = sysAdmins.Where(a => !a.IsActive).ToList();
                if (inactiveAdmins.Any())
                {
                    foreach (var admin in inactiveAdmins)
                    {
                        admin.IsActive = true;
                    }
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}