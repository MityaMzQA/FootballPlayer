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
using FootballPlayer.ViewModels;
using FootballPlayer.DataContext;
using System.IO;

namespace FootballPlayer.Views
{
    /// <summary>
    /// Interaction logic for AddEditPlayer.xaml
    /// </summary>
    public partial class AddEditPlayer : Window
    {
        //public AddEditPlayerViewModel player;
        public AddEditPlayer()
        {
            InitializeComponent();
            //MainWindowViewModel.Flg = flg;
            AddEditPlayerViewModel.aep = this;
            //player = new AddEditPlayerViewModel();
            //DataContext = MainWindow.mainWindowMW;
            DataContext = new AddEditPlayerViewModel();

            MainWindowViewModel.LoadCountriesInComboBox(cmbPlayerNationality);
        }
    }
}
