using MauiAppTempoAgoraJC.Models;
using MauiAppTempoAgoraJC.Services;

namespace MauiAppTempoAgoraJC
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
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = "";

                        dados_previsao = $"Latitude:  {t.lat} \n" +
                                         $"Longitude: {t.lon} \n" +
                                         $"Nascer do Sol: {t.sunrise} \n" +
                                         $"Pôr do Sol: {t.sunset} \n" +
                                         $"Temp Máx: {t.temp_max} °C \n" +
                                         $"Temp Min: {t.temp_min} °C \n" +
                                         $"Descrição Geral: {t.description} \n" +
                                         $"Vento: {t.speed} \n" +
                                         $"Visibilidade: {t.visibility} metros \n";


                        lbl_res.Text = dados_previsao;
                    } else
                    { 
                        lbl_res.Text = "Cidade não encontrada ou erro na escrita.";
                    }

                } else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", ex.Message, "OK");
            }
        }

        private void Button_Clicked_1(object sender, EventArgs e)
        {

        }
    }

}
