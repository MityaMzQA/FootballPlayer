using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.ComponentModel;
using System.Windows.Input;
using FootballPlayer.Commands;
using FootballPlayer.Views;
using FootballPlayer.Models;
using FootballPlayer.DataContext;
using System.IO;
using System.Data.Entity;

namespace FootballPlayer.ViewModels
{
    public class AddEditPlayerViewModel : IDataErrorInfo 
    {
        //ApplicationContext dbPlayer;
        //public AddEditPlayerViewModel()
        //{
        //    dbPlayer = new ApplicationContext();
        //}

        public static AddEditPlayer aep;
        object line;
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Position { get; set; }
        public string Nationality { get; set; }
        public int ClubId { get; set; }

        //private Player selectedPlayer;
        //public DbSet<Player> Players { get; set; }
        public string this[string columnName]
        {
            get
            {
                string error = String.Empty;
                switch (columnName)
                {
                    case "Age":
                        if ((Age < 0) || (Age > 100))
                        {
                            error = "Возраст должен быть больше 0 и меньше 100";
                        }
                        break;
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

        private RelayCommand _addPlayerCommand;
        public RelayCommand AddPlayerCommand
        {
            get
            {
                return _addPlayerCommand ??
                    (_addPlayerCommand = new RelayCommand(obj =>
                    {
                        using (ApplicationContext addPlayer = new ApplicationContext())
                        {
                            Player p = new Player(/*aep.txtBoxNamePlayer.Text,int.Parse(aep.txtBoxAgePlayer.Text),
                            aep.cmbPlayerNationality.Text,aep.cmbPlayerPosition.Text,int.Parse(aep.cmbPlayerClub.Text)*/)
                            { 
                              Name = aep.txtBoxNamePlayer.Text,
                              Age = int.Parse(aep.txtBoxAgePlayer.Text),
                              Nationality = aep.cmbPlayerNationality.Text,
                              Position = aep.cmbPlayerPosition.Text,
                              ClubId = int.Parse(aep.cmbPlayerClub.Text)
                            };
                            addPlayer.Players.Add(p);
                            addPlayer.SaveChanges();
                        }
                    }));
            }
        }

        private RelayCommand _editPlayerCommand;
        public RelayCommand EditPlayerCommand
        {
            get
            {
                return _editPlayerCommand ??
                    (_editPlayerCommand = new RelayCommand(obj =>
                    {
                        Player p;
                        using (ApplicationContext editPlayer = new ApplicationContext())
                        {
                            p = aep.listPlayer.SelectedItem as Player;
                            //p = editPlayer.Players.FirstOrDefault();
                            if (p != null)
                            {
                                line = aep.listPlayer.SelectedItems[0];
                                aep.txtBoxNamePlayer.Text = (line as Player).Name;
                                aep.txtBoxAgePlayer.Text = (line as Player).Age.ToString();
                                aep.cmbPlayerNationality.Text = (line as Player).Nationality;
                                aep.cmbPlayerPosition.Text = (line as Player).Position;
                                aep.cmbPlayerClub.Text = (line as Player).ClubId.ToString();
                                //editPlayer.SaveChanges();
                            }
                        }
                    }));
            }
        }

        private RelayCommand _deletePlayerCommand;
        public RelayCommand DeletePlayerCommand
        {
            get
            {
                return _deletePlayerCommand ??
                    (_deletePlayerCommand = new RelayCommand(obj =>
                    {
                        if (aep.listPlayer.Items.Count != 0)
                        {
                            using (ApplicationContext deletePlayer = new ApplicationContext())
                            {
                                var message = MessageBox.Show("Вы действительно хотите удалить этого игрока?",
                                          "Удалить объект", MessageBoxButton.YesNo, MessageBoxImage.Question);
                                if (message == MessageBoxResult.Yes)
                                {
                                    var line = aep.listPlayer.SelectedItems[0];
                                    //if (((Player)line)._inSQL == true)
                                    //    lstRemoveCards.Add(((Card)line).ID);
                                    deletePlayer.Players.Remove(line as Player);
                                    deletePlayer.SaveChanges();
                                    //addEditClientAndCard.listCard.Items.Refresh();
                                }
                            }
                        }
                    }));
            }
        }

        private RelayCommand _savePlayerCommand;
        public RelayCommand SavePlayerCommand
        {
            get
            {
                return _savePlayerCommand ??
                    (_savePlayerCommand = new RelayCommand(obj =>
                    {
                        using (ApplicationContext savePlayer = new ApplicationContext())
                        {
                            int Id = (aep.listPlayer.SelectedItems[0] as Player).Id;
                            (line as Player).Name = aep.txtBoxNamePlayer.Text;
                            (line as Player).Age = int.Parse(aep.txtBoxAgePlayer.Text);
                            (line as Player).Nationality = aep.cmbPlayerNationality.Text;
                            (line as Player).Position = aep.cmbPlayerPosition.Text;
                            (line as Player).ClubId = int.Parse(aep.cmbPlayerClub.Text);
                            savePlayer.SaveChanges();
                        }
                    }));
            }
        }

        private RelayCommand _cancelPlayerCommand;
        public RelayCommand CancelPlayerCommand
        {
            get
            {
                return _cancelPlayerCommand ??
                    (_cancelPlayerCommand = new RelayCommand(obj =>
                    {
                        aep.Close();
                    }));
            }
        }       
    }
}
