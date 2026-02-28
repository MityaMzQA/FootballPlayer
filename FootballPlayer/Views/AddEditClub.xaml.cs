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
using System.Data.Entity;


namespace FootballPlayer.Views
{
    /// <summary>
    /// Interaction logic for AddEditClub.xaml
    /// </summary>
    public partial class AddEditClub : Window
    {
        //public AddEditClubViewModel club;
        public AddEditClub()
        {
            InitializeComponent();
            //MainWindowViewModel.Flg = flg;
            AddEditClubViewModel.aec = this;
            //club = new AddEditClubViewModel();

            //club.Clubs.Load();
            ////mwvm.Players.Load();
            //listClub.ItemsSource = club.Clubs.Local.ToBindingList();
            //DataContext = MainWindow.mainWindowMW;
            DataContext = new AddEditClubViewModel();

            MainWindowViewModel.LoadCountriesInComboBox(cmbClubCountry);
        }
    }
}
