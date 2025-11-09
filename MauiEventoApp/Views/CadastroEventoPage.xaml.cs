using MauiEventoApp.ViewModels;

namespace MauiEventoApp.Views;

public partial class CadastroEventoPage : ContentPage
{
    public CadastroEventoPage(CadastroEventoViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}