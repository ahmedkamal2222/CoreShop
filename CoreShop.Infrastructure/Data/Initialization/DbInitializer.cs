//using CoreShop.Infrastructure.Data.Interfaces;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CoreShop.Infrastructure.Data.Initialization
//{
//    public class DbInitializer : IDbInitializer
//    {
//        private readonly AppDbContext _context;
//        private readonly ILogger<DbInitializer> _logger;

//        public DbInitializer(AppDbContext context, ILogger<DbInitializer> logger)
//        {
//            _context = context;
//            _logger = logger;
//        }
//        public async Task InitializeAsync()
//        {
//            try
//            {
//                _logger.LogInformation("Checking database migrations...");

//                var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();

//                if (pendingMigrations.Any())
//                {
//                    _logger.LogInformation("Applying migrations...");

//                    await _context.Database.MigrateAsync();

//                    _logger.LogInformation("Database updated successfully.");
//                }
//                else
//                {
//                    _logger.LogInformation("Database already up to date.");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Database migration failed.");
//                throw;
//            }
//        }
//    }
//}
