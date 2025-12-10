using System.Net.Http.Json;
using System;

namespace MauiAppPractica
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient _client = new HttpClient();

        private const string UrlBase = "https://api.jikan.moe/v4/anime/";

        private readonly Random _random = new Random();

        private const int MaxAnime = 5000;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnCounterClicked(object sender, EventArgs e)
        {
            
            for (int intento = 0; intento < 5; intento++) 
            {
                try
                {
                    int idAleatorio = _random.Next(1, MaxAnime + 1);
                    string urlCompleta = UrlBase + idAleatorio;

                    
                    var respuesta = await _client.GetFromJsonAsync<JikanResponse>(urlCompleta);

                    if (respuesta?.data != null)
                    {
                        var anime = respuesta.data;

                        
                        LblNombre.Text = anime.title_english ?? anime.synopsis;

                        string sinopsisCortada = anime.synopsis != null && anime.synopsis.Length > 200
                                                ? anime.synopsis.Substring(0, 200) + "..."
                                                : anime.synopsis;
                        LblDescripcion.Text = $"Sinopsis: {sinopsisCortada}";

                        ImgPersonaje.Source = anime.images?.jpg?.image_url;

                        CounterBtn.Text = $"¡{anime.title_english ?? "Anime"} Cargado! (ID: {idAleatorio})";
                        return; 
                    }
                   
                }
                catch (HttpRequestException ex) when (ex.Message.Contains("404"))
                {
                    if (intento == 4)
                    {
                        await DisplayAlert("Error de Búsqueda", "No se pudo encontrar ningún ID de anime válido después de varios intentos.", "OK");
                        break;
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error de Conexión", $"Ocurrió un error inesperado: {ex.Message}", "OK");
                    return;
                }
            }
        }
    }
}