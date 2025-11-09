using MauiEventoApp.Models;

namespace MauiEventoApp.Views;

[QueryProperty(nameof(Evento), "Evento")]
public partial class ResumoEventoPage : ContentPage
{
    private Evento evento;
    public Evento Evento
    {
        get => evento;
        set
        {
            evento = value;
            OnPropertyChanged();
        }
    }

    public ResumoEventoPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
}