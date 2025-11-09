using MauiEventoApp.ViewModels;
using MauiEventoApp.Views;

namespace MauiEventoApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<CadastroEventoViewModel>();
        builder.Services.AddSingleton<CadastroEventoPage>();
        builder.Services.AddTransient<ResumoEventoPage>();

        return builder.Build();
    }
}