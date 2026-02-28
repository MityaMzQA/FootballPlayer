using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FootballPlayer.Commands;
using FootballPlayer.Views;
using FootballPlayer.Models;
using FootballPlayer.DataContext;
using System.Windows.Input;
using System.Data.Entity;
using System.IO;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;


namespace FootballPlayer.ViewModels
{
    public class MainWindowViewModel
    {
        public static MainWindow mw;
        //public static int Flg;
        ApplicationContext db = new ApplicationContext();
        public ObservableCollection<Club> Clubs { get; set; }
        public ObservableCollection<Player> Players { get; set; }

        public MainWindowViewModel() //: base("DefaultConnection")
        {
            //aeClub.listClub.ItemsSource = Clubs;
            //aePlayer.listPlayer.ItemsSource = Players;
        }
       
        //public DbSet<Club> Clubs { get; set; }
        //public DbSet<Player> Players { get; set; }

        public static void LoadCountriesInComboBox(ComboBox comboBox)
        {
            string stringPath = @"C:\Users\Lenovo\source\repos\FootballPlayer\FootballPlayer\ExternalFiles\country.csv";
            using (StreamReader sr = new StreamReader(stringPath, Encoding.Default))
            {
                int lineNumber = 1;
                string[] str = File.ReadAllLines(stringPath, Encoding.Default);
                string[] eachColumn = str.Select(s => s.Split(';')[2].Trim('"', '"')).ToArray();
                foreach (string s in eachColumn)
                {
                    if (lineNumber != 1)
                        comboBox.Items.Add(s);
                    lineNumber++;
                }
            }
        }

        private RelayCommand _openClubCommand;
        public RelayCommand OpenClubCommand
        {
            get
            {
                return _openClubCommand ??
                    (_openClubCommand = new RelayCommand(obj =>
                    {
                        AddEditClub addEditClub = new AddEditClub();
                        addEditClub.Owner = mw;
                        addEditClub.ShowDialog();
                        db.Clubs.Load();
                        addEditClub.listClub.ItemsSource = db.Clubs.Local.ToBindingList();
                    }));
            }
        }

        private RelayCommand _openPlayerCommand;
        public RelayCommand OpenPlayerCommand
        {
            get
            {
                return _openPlayerCommand ??
                    (_openPlayerCommand = new RelayCommand(obj =>
                    {
                        AddEditPlayer addEditPlayer = new AddEditPlayer();
                        addEditPlayer.Owner = mw;
                        addEditPlayer.ShowDialog();
                        db.Players.Load();
                        addEditPlayer.listPlayer.ItemsSource = db.Players.Local.ToBindingList();
                    }));
            }
        }

        //private RelayCommand _loadDataBaseCommand;
        //public RelayCommand LoadDataBaseCommand
        //{
        //    get
        //    {
        //        return _loadDataBaseCommand ??
        //            (_loadDataBaseCommand = new RelayCommand(obj =>
        //            {
        //                using(ApplicationContext mwvm = new ApplicationContext())
        //                {
        //                    mwvm.Clubs.Load();
        //                    mwvm.Players.Load();
        //                    AddEditClubViewModel.aec.listClub.ItemsSource = mwvm.Clubs.Local.ToBindingList();
        //                    //mw.listClub.ItemsSource = mwvm.Clubs.Local.ToBindingList();
        //                    mwvm.Players.Load();
        //                    AddEditPlayerViewModel.aep.listPlayer.ItemsSource = mwvm.Players.Local.ToBindingList();
        //                    var message = MessageBox.Show("База данных загружена!");
        //                }
        //            }
        //            ));
        //    }
        //}
        //public void LoadDB(bool flg,AddEditPlayer aep = null, AddEditClub aec = null)
        //{
        //    if (flg == true)
        //    {
        //        db.Clubs.Load();
        //        aec.listClub.ItemsSource = db.Clubs.Local.ToBindingList();
        //    }
        //    else
        //    {
        //        db.Players.Load();
        //        aep.listPlayer.ItemsSource = db.Players.Local.ToBindingList();
        //    }
        //}

        private RelayCommand _exitMainWindowCommand;
        public RelayCommand ExitMainWindowCommand
        {
            get
            {
                return _exitMainWindowCommand ??
                    (_exitMainWindowCommand = new RelayCommand(obj =>
                    {
                        mw.Close();
                    }));
            }
        }
    }
}
