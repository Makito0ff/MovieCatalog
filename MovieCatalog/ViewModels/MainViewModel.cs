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

        public RelayCommand OpenListCommand { get; set; }

        public MainViewModel()
        {
            OpenListCommand = new RelayCommand(obj => OpenMovieList());

            if (!DesignerProperties.GetIsInDesignMode(new System.Windows.DependencyObject()))
            {
                OpenMovieList();
            }
        }

        private void OpenMovieList()
        {
            var view = new MovieListView();
            view.DataContext = new MovieListViewModel();
            CurrentView = view;
        }
    }
}