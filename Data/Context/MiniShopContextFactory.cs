using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Context
{
    public class MiniShopContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            
            var optionBuilder = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer(System.Configuration.ConfigurationManager.ConnectionStrings["MiniShopDBString"].ConnectionString);


            return new AppDbContext(optionBuilder.Options);
        }
    }
}
