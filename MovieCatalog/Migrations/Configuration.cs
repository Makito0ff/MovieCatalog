using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.Migrations;

namespace MovieCatalog.Migrations
{
    public sealed class Configuration : DbMigrationsConfiguration<MovieCatalog.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "MovieCatalog.Data.AppDbContext";
        }

        protected override void Seed(MovieCatalog.Data.AppDbContext context)
        {
            
        }
    }
}