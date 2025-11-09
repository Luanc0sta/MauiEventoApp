using MauiEventoApp.Views;

namespace MauiEventoApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ResumoEventoPage), typeof(ResumoEventoPage));
    }
}