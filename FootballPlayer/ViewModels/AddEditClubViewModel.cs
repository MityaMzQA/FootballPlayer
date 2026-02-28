using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.ObjectModel;
using FootballPlayer.Commands;
using FootballPlayer.Views;
using FootballPlayer.Models;
using FootballPlayer.DataContext;

namespace FootballPlayer.ViewModels
{
    public class AddEditClubViewModel : IDataErrorInfo
    {
        //ApplicationContext dbClub;
        //public AddEditClubViewModel()
        //{
        //    dbClub = new ApplicationContext();
        //}

        public static AddEditClub aec;
        object line;
        public string Name { get; set; } = "";
        public string Country { get; set; }

        public string this[string columnName]
        {
            get
            {
                string error = String.Empty;
                switch (columnName)
                {
                    case "Name":
                        if (String.IsNullOrEmpty(Name))
                        {
                            error = "Имя не должно быть пустым";
                        }
                        break;
                }
                return error;
            }
        }
        public string Error
        {
            get { throw new NotImplementedException(); }
        }

        private RelayCommand _addClubCommand;
        public RelayCommand AddClubCommand
        {
            get
            {
                return _addClubCommand ??
                    (_addClubCommand = new RelayCommand(obj =>
                    {
                        using (ApplicationContext addClub = new ApplicationContext())
                        {
                            //Id = addClub.Clubs.Count() > 0 ? addClub.Clubs.Max<Club>(x => x.Id) + 1 : 1;
                            Club c = new Club() 
                            {
                                //Id = addClub.Clubs.Count() > 0 ? addClub.Clubs.Max<Club>(x => x.Id) + 1 : 1,
                                Name = aec.txtBoxNameClub.Text, 
                                Country = aec.cmbClubCountry.Text
                            };
                            addClub.Clubs.Add(c);
                            addClub.SaveChanges();
                        }
                    }));
            }
        }

        private RelayCommand _editClubCommand;
        public RelayCommand EditClubCommand
        {
            get
            {
                return _editClubCommand ??
                    (_editClubCommand = new RelayCommand(obj =>
                    {
                        Club c;
                        using (ApplicationContext editPlayer = new ApplicationContext())
                        {
                            c = aec.listClub.SelectedItem as Club;
                            //p = editPlayer.Players.FirstOrDefault();
                            if (c != null)
                            {
                                line = aec.listClub.SelectedItems[0];
                                aec.txtBoxNameClub.Text = (line as Club).Name;
                                aec.cmbClubCountry.Text = (line as Club).Country;
                                editPlayer.SaveChanges();
                            }
                            //editPlayer.SaveChanges();
                        }
                    }));
            }
        }

        private RelayCommand _deleteClubCommand;
        public RelayCommand DeleteClubCommand
        {
            get
            {
                return _deleteClubCommand ??
                    (_deleteClubCommand = new RelayCommand(obj =>
                    {
                        if (aec.listClub.Items.Count != 0)
                        {
                            using (ApplicationContext deleteClub = new ApplicationContext())
                            {
                                var message = MessageBox.Show("Вы действительно хотите удалить этот клуб?",
                                          "Удалить объект", MessageBoxButton.YesNo, MessageBoxImage.Question);
                                if (message == MessageBoxResult.Yes)
                                {
                                    var line = aec.listClub.SelectedItems[0];
                                    //if (((Player)line)._inSQL == true)
                                    //    lstRemoveCards.Add(((Card)line).ID);
                                    deleteClub.Clubs.Remove(line as Club);
                                    deleteClub.SaveChanges();
                                    //addEditClientAndCard.listCard.Items.Refresh();
                                }
                            }
                        }
                    }));
            }
        }

        private RelayCommand _saveClubCommand;
        public RelayCommand SaveClubCommand
        {
            get
            {
                return _saveClubCommand ??
                    (_saveClubCommand = new RelayCommand(obj =>
                    {
                        using (ApplicationContext saveClub = new ApplicationContext())
                        {
                            int Id = (aec.listClub.SelectedItems[0] as Club).Id;
                            (line as Club).Name = aec.txtBoxNameClub.Text;
                            (line as Club).Country = aec.cmbClubCountry.Text;
                            saveClub.SaveChanges();
                        }
                    }));
            }
        }

        private RelayCommand _cancelClubCommand;
        public RelayCommand CancelClubCommand
        {
            get
            {
                return _cancelClubCommand ??
                    (_cancelClubCommand = new RelayCommand(obj =>
                    {
                        aec.Close();
                    }));
            }
        }        
    }
}
