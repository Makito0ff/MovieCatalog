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
    public class DirectorListViewModel : ViewModelBase
    {
        public ObservableCollection<DirectorItemDto> Directors { get; set; }

        private DirectorItemDto _selectedDirector;
        public DirectorItemDto SelectedDirector
        {
            get { return _selectedDirector; }
            set { _selectedDirector = value; OnPropertyChanged();  }
        }

        private string _fullName;
        public string FullName { get { return _fullName; } set { _fullName = value; OnPropertyChanged(); } }

        public RelayCommand LoadCommand { get; set; }
        public RelayCommand AddCommand { get; set; }
        public RelayCommand UpdateCommand { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand SelectDirectorCommand { get; set; }

        public DirectorListViewModel()
        {
            Directors = new ObservableCollection<DirectorItemDto>();

            LoadCommand = new RelayCommand(obj => Load());
            AddCommand = new RelayCommand(obj => Add());
            UpdateCommand = new RelayCommand(obj => Update());
            DeleteCommand = new RelayCommand(obj => Delete(), obj => SelectedDirector != null);
            SelectDirectorCommand = new RelayCommand(obj => SelectDirector(obj));

            Load();
        }

        private void Load()
        {
            Directors.Clear();
            using (var context = new AppDbContext())
            {
                var list = context.Directors
                    .OrderBy(d => d.FullName)
                    .Select(d => new DirectorItemDto
                    {
                        DirectorId = d.DirectorId,
                        FullName = d.FullName
                    })
                    .ToList();

                foreach (var item in list) Directors.Add(item);
            }
        }

        private void SelectDirector(object obj)
        {
            if (obj is DirectorItemDto dto)
            {
                SelectedDirector = dto;
                FullName = dto.FullName;
            }
        }

        private void Add()
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                MessageBox.Show("Введите ФИО режиссёра", "Внимание");
                return;
            }

            using (var context = new AppDbContext())
            {
                context.Directors.Add(new Director { FullName = FullName });
                context.SaveChanges();
            }

            FullName = "";
            SelectedDirector = null;
            Load();
        }

        private void Update()
        {
            if (SelectedDirector == null) return;

            using (var context = new AppDbContext())
            {
                var director = context.Directors.Find(SelectedDirector.DirectorId);
                if (director == null) return;

                director.FullName = FullName;
                context.SaveChanges();
            }

            FullName = "";
            SelectedDirector = null;
            Load();
        }

        private void Delete()
        {
            if (SelectedDirector == null) return;

            using (var context = new AppDbContext())
            {
                var hasMovies = context.Movies.Any(m => m.DirectorId == SelectedDirector.DirectorId);
                if (hasMovies)
                {
                    MessageBox.Show("Нельзя удалить режиссёра: у него есть фильмы. Сначала удалите или измените эти фильмы", "Ошибка");
                    return;
                }

                var director = context.Directors.Find(SelectedDirector.DirectorId);
                if (director != null)
                {
                    context.Directors.Remove(director);
                    context.SaveChanges();
                }
            }

            FullName = "";
            SelectedDirector = null;
            Load();
        }
    }
}
