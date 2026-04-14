using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFCoreMigration.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            optionsBuilder.UseSqlServer(
                @"Server=FLORA\SQLEXPRESS;
                  Database=EFCoreMigrationDB;
                  Trusted_Connection=True;
                  MultipleActiveResultSets=true;
                  TrustServerCertificate=True"
);


            return new AppDbContext(optionsBuilder.Options);
        }
    }
}