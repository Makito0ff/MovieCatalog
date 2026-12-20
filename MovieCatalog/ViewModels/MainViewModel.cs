using System.ComponentModel;
using System.Windows.Controls;
using MovieCatalog.Views;

namespace MovieCatalog.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private UserControl _currentView;
        public UserControl CurrentView
        {
            get { return _currentView; }
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenMoviesCommand { get; set; }
        public RelayCommand OpenDirectorsCommand { get; set; }
        public RelayCommand OpenGenresCommand { get; set; }

        public MainViewModel()
        {
            OpenMoviesCommand = new RelayCommand(obj => OpenMovies());
            OpenDirectorsCommand = new RelayCommand(obj => OpenDirectors());
            OpenGenresCommand = new RelayCommand(obj => OpenGenres());

            OpenMovies();
        }

        private void OpenMovies()
        {
            var view = new MovieListView();
            view.DataContext = new MovieListViewModel();
            CurrentView = view;
        }

        private void OpenDirectors()
        {
            var view = new DirectorListView();
            view.DataContext = new DirectorListViewModel();
            CurrentView = view;
        }

        private void OpenGenres()
        {
            var view = new GenreListView();
            view.DataContext = new GenreListViewModel();
            CurrentView = view;
        }
    }
}