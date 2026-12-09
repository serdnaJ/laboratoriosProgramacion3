namespace S11P4
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        public async void OnNavigateClicked(Object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PersonajesPage());
        }
    }
}
