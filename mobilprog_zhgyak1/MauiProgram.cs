using Microsoft.Extensions.Logging;

namespace mobilprog_zhgyak1
{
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
           builder.Services.AddSingleton<MainPageViewModel>(); //
            builder.Services.AddSingleton<MainPage>(); //
            // Mi az a Singleton? Azt jelenti, hogy a program futása során ebből az oldalból és ViewModelből egyetlen egy példány létezik a memóriában – tehát ha elnavigálunk róla és visszajövünk, megmaradnak a listáink!
            builder.Services.AddTransient<EditPageViewModel>();
                builder.Services.AddTransient<EditPage>();
            // az AboutPage-et nem kellett regisztrálni a MauiProgram.cs-ben, mert nincs paramétere a konstruktorának, így a Shell magától is létre tudja hozni
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
