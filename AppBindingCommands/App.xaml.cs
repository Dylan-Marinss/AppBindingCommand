using Microsoft.Extensions.DependencyInjection;

namespace AppBindingCommands
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            DateTime data = DateTime.Now; //Variavel que vai ser usada somente nesse bloco de codigo
            Preferences.Set("dtAtual", data); //Guardar dados no aplicativos, pode ser utilizada em varios blocos de codigo
            Preferences.Set("AcaoInical", $"* App executado às {data}");
        }

        protected override void OnStart() // qunando tem override Já foi devido e há uma possibilidade de sobrescrever ele
        {
            base.OnStart();
            Preferences.Set("AcaoStart", $"App iniciado às {DateTime.Now}");
        }

        protected override void OnSleep()
        {
            base.OnSleep();
            Preferences.Set("AcaoSleep", $"App segundo plano às {DateTime.Now}");
        }

        protected override void OnResume()
        {
            base.OnResume();
            Preferences.Set("AcaoResume", $"App iniciado às {DateTime.Now}");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}