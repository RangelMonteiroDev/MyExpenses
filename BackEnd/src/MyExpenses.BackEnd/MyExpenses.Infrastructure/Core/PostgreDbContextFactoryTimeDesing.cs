using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Infrastructure.Contexts;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Xml.Linq;
using MediatR;

namespace MyExpenses.Infrastructure.Core
{   
    //Classe necessária para que fosse possivel criar o banco
    //sem ela o EfCore não iria conseguir
    public class PostgreDbContextFactoryTimeDesing : IDesignTimeDbContextFactory<PostgreDbContext>
    {
        public PostgreDbContext CreateDbContext(string[] args)
        {
            var connectionString = "Host=***;Port=***;Password=***;User Id=***;database=MyExpensesDB";

            var optionsBuilder = new DbContextOptionsBuilder<PostgreDbContext>();

            optionsBuilder.UseNpgsql(connectionString);

            return new PostgreDbContext(optionsBuilder.Options);
        }
    }
}
