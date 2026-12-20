using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Data.Entity;
using MovieCatalog.Data;
using MovieCatalog.DTOs;
using MovieCatalog.Models;
using System.Windows;

namespace MovieCatalog.ViewModels
{
    public class MovieListViewModel : ViewModelBase
    {
        public ObservableCollection<MovieItemDto> Movies { get; set; }

        private MovieItemDto _selectedMovie;
        public MovieItemDto SelectedMovie
        {
            get { return _selectedMovie; }
            set { _selectedMovie = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Genre> Genres { get; set; }
        public ObservableCollection<Director> Directors { get; set; }

        private string _title;
        public string Title { get { return _title; } set { _title = value; OnPropertyChanged(); } }

        private int _year;
        public int Year { get { return _year; } set { _year = value; OnPropertyChanged(); } }

        private double _rating;
        public double Rating { get { return _rating; } set { _rating = value; OnPropertyChanged(); } }

        private string _description;
        public string Description { get { return _description; } set { _description = value; OnPropertyChanged(); } }

        private Genre _selectedGenreForForm;
        public Genre SelectedGenreForForm { get { return _selectedGenreForForm; } set { _selectedGenreForForm = value; OnPropertyChanged(); } }

        private Director _selectedDirectorForForm;
        public Director SelectedDirectorForForm { get { return _selectedDirectorForForm; } set {_selectedDirectorForForm = value; OnPropertyChanged(); } }

        public RelayCommand LoadCommand { get; set; }
        public RelayCommand AddCommand { get; set; }
        public RelayCommand UpdateCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand SelectMovieCommand { get; set; }

        public MovieListViewModel()
        {
            Movies = new ObservableCollection<MovieItemDto>();
            Genres = new ObservableCollection<Genre>();
            Directors = new ObservableCollection<Director>();

            LoadCommand = new RelayCommand(obj => Load());
            AddCommand = new RelayCommand(obj => Add());
            UpdateCommand = new RelayCommand(obj => Update());
            DeleteCommand = new RelayCommand(obj => Delete(), obj => SelectedMovie != null);
            SelectMovieCommand = new RelayCommand(obj => SelectMovie(obj));

            Load();
        }

        private void Load()
        {
            Movies.Clear();
            Genres.Clear();
            Directors.Clear();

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

                foreach (var item in list) Movies.Add(item);

                foreach (var g in context.Genres.ToList()) Genres.Add(g);
                foreach (var d in context.Directors.ToList()) Directors.Add(d);
            }
        }

        private void SelectMovie(object obj)
        {
            if (obj is MovieItemDto dto)
            {
                SelectedMovie = dto;
                Title = dto.Title;
                Year = dto.Year;
                Rating = dto.Rating;
                Description = dto.Description;

                using (var context = new AppDbContext())
                {
                    var movie = context.Movies.Find(dto.MovieId);
                    if (movie != null)
                    {
                        SelectedGenreForForm = Genres.FirstOrDefault(g => g.GenreId == movie.GenreId);
                        SelectedDirectorForForm = Directors.FirstOrDefault(d => d.DirectorId == movie.DirectorId);
                    }
                }
            }
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(Title) || SelectedGenreForForm == null || SelectedDirectorForForm == null)
            {
                MessageBox.Show("Заполните название, жанр и режиссёра", "Внимание");
                return;
            }

            using (var context = new AppDbContext())
            {
                context.Movies.Add(new Movie
                {
                    Title = Title,
                    Year = Year,
                    Rating = Rating,
                    Description = Description,
                    GenreId = SelectedGenreForForm.GenreId,
                    DirectorId = SelectedDirectorForForm.DirectorId
                });
                context.SaveChanges();
            }

            ClearForm();
            Load();
        }

        private void Update()
        {
            if (SelectedMovie == null) return;

            using (var context = new AppDbContext())
            {
                var movie = context.Movies.Find(SelectedMovie.MovieId);
                if (movie == null) return;

                movie.Title = Title;
                movie.Year = Year;
                movie.Rating = Rating;
                movie.Description = Description;
                movie.GenreId = SelectedGenreForForm.GenreId;
                movie.DirectorId = SelectedDirectorForForm.DirectorId;

                context.SaveChanges();
            }

            ClearForm();
            Load();
        }

        private void Delete()
        {
            if (SelectedMovie == null) return;

            using (var context = new AppDbContext())
            {
                var movie = context.Movies.Find(SelectedMovie.MovieId);
                if (movie != null)
                {
                    context.Movies.Remove(movie);
                    context.SaveChanges();
                }
            }

            ClearForm();
            Load();
        }

        private void ClearForm()
        {
            SelectedMovie = null;
            Title = "";
            Year = 0;
            Rating = 0;
            Description = "";
            SelectedGenreForForm = null;
            SelectedDirectorForForm = null;
        }
    }
}
