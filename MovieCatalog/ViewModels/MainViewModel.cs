using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieCatalog.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private ViewModelBase _currentView;
        public ViewModelBase CurrentView
        {
            get { return _currentView; }
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenListCommand { get; set; }

        public MainViewModel()
        {
            CurrentView = new MovieListViewModel();
            OpenListCommand = new RelayCommand(obj => CurrentView = new MovieListViewModel());
        }
    }
}
