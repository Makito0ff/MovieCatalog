using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        public RelayCommand OpenListCommand { get; set; }

        public MainViewModel()
        {
            OpenListCommand = new RelayCommand(obj => OpenMovieList());
            OpenMovieList();
        }

        private void OpenMovieList()
        { 
            var view = new MovieListView();
            view.DataContext = new MovieListViewModel();
            CurrentView = view;
        }
    }
}
 