using System.Net.Http.Json;
namespace S11P4
{
    public partial class PersonajesPage : ContentPage
    {
        HttpClient client = new HttpClient();
        public PersonajesPage()
        {
            InitializeComponent();
            CargarPersonajes();
        }

        public async void CargarPersonajes()
        {
            try
            {
                var respuesta = await client.GetFromJsonAsync<RespuestaPersonajes>
                               ("https://rickandmortyapi.com/api/character");
                PersonajesList.ItemsSource = respuesta.results;
            }
            catch (Exception e)
            {
            }
        }
    }
}