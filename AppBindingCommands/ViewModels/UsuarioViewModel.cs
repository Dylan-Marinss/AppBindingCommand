using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;

namespace AppBindingCommands.ViewModels
{
    public class UsuarioViewModel : INotifyPropertyChanged
    {


        public UsuarioViewModel()
        {
            ShowMessageCommand = new Command(ShowMessage);
            CountCommand = new Command(async() => await CountCharacters());
            ClearCommand = new Command(async() => await CleanConfirmation());
            OptionCommand = new Command(async() => {await ShowOptions();});
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged(string propertyName) /*Durante a mudança de propriedade */
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string name = string.Empty; /*Crtl R+E para gerar uma propriedade*/

        public string Name 
        { 
            get => name;
            set
            { 
                if (name == null)
                {
                    return;
                }

                name = value; 
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DisplayName));
            }
        }

        public string DisplayName => $"Nome digitado: {Name}";

        string displayMessage = string.Empty;
        public string DisplayMessage
        {
            get => displayMessage;
            set
            {
                if (displayMessage == null)
                {
                    return;
                }

                displayMessage = value;
                OnPropertyChanged(nameof(DisplayMessage));
            }
        }

        public ICommand ShowMessageCommand { get; }

        public void ShowMessage()
        {
            DateTime data = Preferences.Get("dtAtual", DateTime.MinValue);
            DisplayMessage = $"Boa noite {Name}, Hoje é {data}";

        }


        public async Task CountCharacters()
        {
            string nameLenght = string.Format("Seu nome tem {0} Letras", name.Length);

            await Application.Current.MainPage.DisplayAlert("Informação", nameLenght, "Ok");
        }

        public ICommand CountCommand { get; }

       public async Task CleanConfirmation()
        {
            if (await Application.Current.MainPage.DisplayAlert("Confirmação", "Confirma limpeza dos dados?", "Yes", "No"))
            {
                Name = string.Empty;
                DisplayMessage = string.Empty;
                OnPropertyChanged(Name);
                OnPropertyChanged(DisplayMessage);

                await Application.Current.MainPage.DisplayAlert("Informação", "Limpeza realizada com sucesso", "Ok");
            }
        }

        public ICommand ClearCommand { get; }

        public async Task ShowOptions()
        {
            string result = await Application.Current.MainPage.DisplayActionSheet("Selecione uma opção: ", "", "Cancelar", "Limpar", "Contar Caracteres", "Exibir Saudação");
            
            if(result != null)
            {
                if(result.Equals("Limpar"))
                    await CleanConfirmation();
                if(result.Equals("Contar Caracteres"))
                    await CountCharacters();
                if (result.Equals("Exibir Saudação"))
                     ShowMessage();
            }
        }

        public ICommand OptionCommand { get; }





        }
    }
