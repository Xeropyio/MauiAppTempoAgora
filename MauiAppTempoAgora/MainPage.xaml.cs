using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;
using System.Threading.Tasks;
using Microsoft.Maui.Networking;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                //verificando a conexão com a internet antes de fazer a requisição
                if (Connectivity.NetworkAccess != NetworkAccess.Internet)
                {
                    await DisplayAlert("Ops", "Sem conexão com a internet. Verifique sua conexão e tente novamente.", "OK");
                    return;
                }

                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude: {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Descrição: {t.description} \n" +
                                         $"Velocidade do Vento: {t.speed} m/s \n" +
                                         $"Visibilidade: {t.visibility} metros \n" +
                                         $"Nascer do Sol: {t.sunrise} \n" +
                                         $"Pôr do Sol: {t.sunset} \n" +
                                         $"Temp. Máx.: {t.temp_max} \n" +
                                         $"Temp. Min.: {t.temp_min} \n";

                        lbl_res.Text = dados_previsao;

                    }
                    else
                    {
                        //mensagem para cidade não encontrada ou outro erro HTTP
                        lbl_res.Text = "Cidade não encontrada ou dados de previsão não disponíveis.";
                    }
                }
                else
                {
                    lbl_res.Text = "Preencha a cidade!";
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Ops", "Ocorreu um erro inesperado: " + ex.Message, "OK");
            }
        }
    }

}