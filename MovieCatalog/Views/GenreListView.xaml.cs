using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MovieCatalog.DTOs;
using MovieCatalog.ViewModels;

namespace MovieCatalog.Views
{
    public partial class GenreListView : UserControl
    {
        public GenreListView()
        {
            InitializeComponent();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is GenreListViewModel vm && sender is DataGrid grid)
            {
                if (grid.SelectedItem is GenreItemDto dto)
                {
                    vm.SelectGenreCommand.Execute(dto);
                }
            }
        }
    }
}
