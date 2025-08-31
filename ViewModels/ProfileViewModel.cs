
using System.ComponentModel;
using System.Windows.Input;
using MauiApp3.Models;

namespace MauiApp3.ViewModels
{
    public class ProfileViewModel : INotifyPropertyChanged
    {
        private UserProfile _user;

        public UserProfile User
        {
            get => _user;
            set
            {
                _user = value;
                OnPropertyChanged(nameof(User));
            }
        }

        public string Name
        {
            get => User.Name;
            set
            {
                if (User.Name != value)
                {
                    User.Name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public int Age
        {
            get => User.Age;
            set
            {
                if (User.Age != value)
                {
                    User.Age = value;
                    OnPropertyChanged(nameof(Age));
                }
            }
        }

        public string Description
        {
            get => User.Description;
            set
            {
                if (User.Description != value)
                {
                    User.Description = value;
                    OnPropertyChanged(nameof(Description));
                }
            }
        }

        public string ImageUrl
        {
            get => User.ImageUrl;
            set
            {
                if (User.ImageUrl != value)
                {
                    User.ImageUrl = value;
                    OnPropertyChanged(nameof(ImageUrl));
                }
            }
        }

        public ICommand SaveCommand { get; }

        public ProfileViewModel()
        {
            User = new UserProfile
            {
                Name = "Bautista Vera",
                Age = 21,
                Description = "Estudiante de informática",
                ImageUrl = "bautista.png"
            };

            SaveCommand = new Command(SaveProfile);
        }

        private void SaveProfile()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                App.Current.MainPage.DisplayAlert("Error", "El nombre no puede estar vacío", "OK");
                return;
            }

            App.Current.MainPage.DisplayAlert("Éxito", "Perfil guardado correctamente", "OK");
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
