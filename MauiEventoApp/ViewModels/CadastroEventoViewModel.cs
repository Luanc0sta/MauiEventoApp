using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiEventoApp.Models;
using MauiEventoApp.Views;

namespace MauiEventoApp.ViewModels;

public partial class CadastroEventoViewModel : ObservableObject
{
    [ObservableProperty]
    private string nome;

    [ObservableProperty]
    private DateTime dataInicio = DateTime.Today;

    [ObservableProperty]
    private DateTime dataTermino = DateTime.Today;

    [ObservableProperty]
    private int numeroParticipantes;

    [ObservableProperty]
    private string local;

    [ObservableProperty]
    private double custoPorParticipante;

    [RelayCommand]
    private async Task CadastrarEvento()
    {
        var novoEvento = new Evento
        {
            Nome = Nome,
            DataInicio = DataInicio,
            DataTermino = DataTermino,
            NumeroParticipantes = NumeroParticipantes,
            Local = Local,
            CustoPorParticipante = CustoPorParticipante
        };

        await Shell.Current.GoToAsync(nameof(ResumoEventoPage), true,
            new Dictionary<string, object> { { "Evento", novoEvento } });
    }
}