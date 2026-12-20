using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows;
using MovieCatalog.Data;
using MovieCatalog.DTOs;
using MovieCatalog.Models;

namespace MovieCatalog.ViewModels
{
    public class GenreListViewModel : ViewModelBase
    {
        public ObservableCollection<GenreItemDto> Genres { get; set; }

        private GenreItemDto _selectedGenre;
        public GenreItemDto SelectedGenre
        {
            get { return _selectedGenre; }
            set { _selectedGenre = value; OnPropertyChanged(); }
        }

        private string _name;
        public string Name { get { return _name; } set { _name = value; OnPropertyChanged(); } }

        public RelayCommand LoadCommand { get; set; }
        public RelayCommand AddCommand { get; set; }
        public RelayCommand UpdateCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand SelectGenreCommand { get; set; }

        public GenreListViewModel()
        {
            Genres = new ObservableCollection<GenreItemDto>();

            LoadCommand = new RelayCommand(obj => Load());
            AddCommand = new RelayCommand(obj => Add());
            UpdateCommand = new RelayCommand(obj => Update());
            DeleteCommand = new RelayCommand(obj => Delete(), obj => SelectedGenre != null);
            SelectGenreCommand = new RelayCommand(obj => SelectGenre(obj));

            Load();
        }

        private void Load()
        {
            Genres.Clear();
            using (var context = new AppDbContext())
            {
                var list = context.Genres
                    .OrderBy(g => g.Name)
                    .Select(g => new GenreItemDto
                    {
                        GenreId = g.GenreId,
                        Name = g.Name
                    })
                    .ToList();

                foreach (var item in list) Genres.Add(item);
            }
        }

        private void SelectGenre(object obj)
        {
            if (obj is GenreItemDto dto)
            {
                SelectedGenre = dto;
                Name = dto.Name;
            }   
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Введите название жанра", "Внимание");
                return;
            }

            using (var context = new AppDbContext())
            {
                context.Genres.Add(new Genre { Name = Name });
                context.SaveChanges();
            }

            Name = "";
            SelectedGenre = null;
            Load();
        }

        private void Update()
        {
            if (SelectedGenre == null) return;

            using (var context = new AppDbContext())
            {
                var genre = context.Genres.Find(SelectedGenre.GenreId);
                if (genre == null) return;

                genre.Name = Name;
                context.SaveChanges();
            }

            Name = "";
            SelectedGenre = null;
            Load();
        }

        private void Delete()
        {
            if (SelectedGenre == null) return;

            using (var context = new AppDbContext())
            {
                var hasMovies = context.Movies.Any(m => m.GenreId == SelectedGenre.GenreId);
                if (hasMovies)
                {
                    MessageBox.Show("Нельзя удалить жанр: у него есть фильм. Сначала удалите или измените эти фильмы", "Ошибка");
                    return;
                }

                var genre = context.Genres.Find(SelectedGenre.GenreId);
                if (genre != null)
                {
                    context.Genres.Remove(genre);
                    context.SaveChanges();
                }
            }

            Name = "";
            SelectedGenre = null;
            Load();
        }
    }
}
