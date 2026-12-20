using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using MovieCatalog.Models;
using MovieCatalog.Migrations;
using System.Data.Entity.Migrations.Infrastructure;
using System.Windows.Controls;
using System.Data.Entity.Migrations;

namespace MovieCatalog.Data
{
    public class DbInitializer : CreateDatabaseIfNotExists<AppDbContext>
    {
        protected override void Seed(AppDbContext context)
        {

        }
    }

    public static class SeedData
    {
        public static void Init()
        {
            Database.SetInitializer(new DbInitializer());

            using (var context = new AppDbContext())
            {
                if (!context.Genres.Any())
                {
                    var horror = new Genre { Name = "Ужасы" };
                    var thriller = new Genre { Name = "Триллер" };
                    var slasher = new Genre { Name = "Слэшер" };

                    var patrick = new Director { FullName = "Патрик Люссье" };
                    var joseph = new Director { FullName = "Джозеф Зито" };
                    var sean = new Director { FullName = "Шон Каннингем" };
                    var james = new Director { FullName = "Джеймс Вонг" };

                    context.Genres.AddRange(new[] { horror, thriller, slasher });
                    context.Directors.AddRange(new[] { patrick, joseph, sean, james });
                    context.SaveChanges();

                    context.Movies.AddRange(new[]
                    {
                        new Movie
                        {
                            Title = "Мой кровавый Валентин",
                            Year = 2009,
                            Rating = 5.4,
                            Description = "Маньяк в противогазе возвращается в родной город и убивает тех, кто остался в живых после встречи с Гарри Уорденом в шахте",
                            GenreId = slasher.GenreId,
                            DirectorId = patrick.DirectorId
                        },
                        new Movie
                        {
                            Title = "Незнакомец",
                            Year = 1981,
                            Rating = 6.2,
                            Description = "Ветеран Второй мировой в военной форме убивает выпускников в городке Эйвон-Парк, оставляя розу на месте преступления",
                            GenreId = slasher.GenreId,
                            DirectorId = joseph.DirectorId
                        },
                        new Movie
                        {
                            Title = "Пятница 13-е",
                            Year = 1980,
                            Rating = 6.5,
                            Description = "Джейсон Вурхиз мстит за смерть своей матери в лагере",
                            GenreId = slasher.GenreId,
                            DirectorId = sean.DirectorId
                        },
                        new Movie
                        {
                            Title = "Пункт назначения",
                            Year = 2000,
                            Rating = 6.7,
                            Description = "Смерть идет по пятам выживших в авиакатастрофе студентов и учителей",
                            GenreId = thriller.GenreId,
                            DirectorId = james.DirectorId
                        }
                    });
                    context.SaveChanges();
                }
            }
        }
    }
}
