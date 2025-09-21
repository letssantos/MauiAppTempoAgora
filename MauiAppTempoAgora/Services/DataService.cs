using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            if (!NetworkInterface.GetIsNetworkAvailable())
                throw new InvalidOperationException("Sem conexão com a internet.");

            string chave = "be179beee40b35a0e74cb0586cd0185d";
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                switch (resp.StatusCode)
                {
                    case HttpStatusCode.OK:
                        string json = await resp.Content.ReadAsStringAsync();
                        var rascunho = JObject.Parse(json);

                        DateTime time = new();
                        DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                        DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                        return new Tempo
                        {
                            lat = (double)rascunho["coord"]["lat"],
                            lon = (double)rascunho["coord"]["lon"],
                            description = (string)rascunho["weather"][0]["description"],
                            main = (string)rascunho["weather"][0]["main"],
                            temp_min = (double)rascunho["main"]["temp_min"],
                            temp_max = (double)rascunho["main"]["temp_max"],
                            sunrise = sunrise.ToString(),
                            sunset = sunset.ToString(),
                            speed = (double)rascunho["wind"]["speed"],
                            visibility = (int)rascunho["visibility"],
                        };

                    case HttpStatusCode.NotFound:
                        throw new Exception("Cidade não encontrada. Verifique o nome digitado.");

                    case HttpStatusCode.BadRequest:
                        throw new Exception("Requisição inválida. Verifique os parâmetros.");

                    case HttpStatusCode.Unauthorized:
                        throw new Exception("Acesso não autorizado. Verifique sua chave de API.");

                    case HttpStatusCode.InternalServerError:
                        throw new Exception("Erro interno no servidor. Tente novamente mais tarde.");

                    default:
                        throw new Exception($"Erro inesperado: {resp.StatusCode}");
                }
            }
        }
    }
}
