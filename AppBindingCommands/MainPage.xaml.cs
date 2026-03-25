namespace AppBindingCommands
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void btnAtualizarInformacoes_Clicked(object sender, EventArgs e)
        {
            string inforamacoes = string.Empty;

            if (Preferences.ContainsKey("AcaoInicial"))
                inforamacoes += Preferences.Get("AcaoInicial", string.Empty);

             if (Preferences.ContainsKey("AcaoStart"))
                inforamacoes += Preferences.Get("AcaoStart", string.Empty);

            if (Preferences.ContainsKey("AcaoSleep"))
                inforamacoes += Preferences.Get("AcaoSleep", string.Empty);

            if (Preferences.ContainsKey("AcaoResume"))
                inforamacoes += Preferences.Get("AcaoResume", string.Empty);

            lblInformacoes.Text = inforamacoes;
        }
    }
}
