using System;
using Microsoft.Maui.Controls;

namespace Aplicativo1;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularImcClicked(object sender, EventArgs e)
    {
        if (double.TryParse(PesoEntry.Text, out double peso) &&
            double.TryParse(AlturaEntry.Text, out double altura) &&
            peso > 0 && altura > 0)
        {
            double imc = peso / (altura * altura);
            string classificacao = ClassificarImc(imc);

            ResultadoLabel.Text = $"IMC: {imc:F2}\nClassificação: {classificacao}";
        }
        else
        {
            ResultadoLabel.Text = "Por favor, insira valores válidos para peso e altura.";
        }
    }

    private string ClassificarImc(double imc)
    {
        if (imc < 18.5)
            return "Abaixo do peso";
        else if (imc < 25)
            return "Peso normal";
        else if (imc < 30)
            return "Sobrepeso";
        else if (imc < 35)
            return "Obesidade grau I";
        else if (imc < 40)
            return "Obesidade grau II";
        else
            return "Obesidade grau III";
    }
}
