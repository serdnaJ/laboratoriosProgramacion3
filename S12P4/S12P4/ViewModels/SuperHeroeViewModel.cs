using S12P4.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace S12P4.ViewModels
{
    public class SuperHeroeViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<SuperHero> Heroes { get; set; }
        public SuperHero selectedHero;
        public SuperHero SelectedHero
        {
            get => selectedHero;
            set
            {
                if (SelectedHero != value)
                {
                    selectedHero = value;
                    OnPropertyChanged(nameof(SelectedHero));
                }
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        public ICommand ShowHeroCommand { get; set; }
        public SuperHeroeViewModel()
        {
            Heroes = new ObservableCollection<SuperHero>
            {
                new SuperHero { Name = "Superman", Power = "Super Fuerza", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcR-PED7CXbXJvp1yagvPfnqZLub_mpHWL-MZqEz8DL1Bw&s=10" },
                new SuperHero { Name = "Batman", Power = "Inteligencia", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTmUUR9w0KuVyv67awd8-4jVtJzxIRMcBNYmbySbE3g7A&s=10" },
                new SuperHero { Name = "Wonder Woman", Power = "Super Fuerza", Image = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTYON1bkiGzWn8WYVbx1fduJNRw4mKWvATabJUUqrZqjQ&s=10" }
            };
        }
    }
}
