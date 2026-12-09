namespace S1P4
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }
        public async void OnNavigateClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Personajes());
        }
    }
}
