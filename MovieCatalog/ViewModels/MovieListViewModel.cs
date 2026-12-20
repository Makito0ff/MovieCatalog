using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Data.Entity;
using MovieCatalog.Data;
using MovieCatalog.DTOs;

namespace MovieCatalog.ViewModels
{
    public class MovieListViewModel : ViewModelBase
    {
        public ObservableCollection<MovieItemDto> Movies { get; set; }
        public RelayCommand LoadCommand { get; set; }

        public MovieListViewModel()
        {
            Movies = new ObservableCollection<MovieItemDto>();
            LoadCommand = new RelayCommand(obj => Load());
            Load();
        }

        private void Load()
        {
            Movies.Clear();
            using (var context = new AppDbContext())
            {
                var list = context.Movies
                    .Include(m => m.Genre)
                    .Include(m => m.Director)
                    .OrderBy(m => m.Title)
                    .Select(m => new MovieItemDto
                    {
                        MovieId = m.MovieId,
                        Title = m.Title,
                        Year = m.Year,
                        Rating = m.Rating,
                        GenreName = m.Genre.Name,
                        DirectorName = m.Director.FullName,
                        Description = m.Description
                    })
                    .ToList();

                foreach (var item in list)
                {
                    Movies.Add(item);
                }
            }
        }
    }
}
