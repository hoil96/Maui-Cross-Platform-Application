using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using static Assessement2.views.DashBoardPg;

namespace Assessement2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<Database>();
            builder.Services.AddSingleton<Assessement2.Services.IChartDataService,
                                          Assessement2.Services.ChartDataService>();
            builder.Services.AddTransient<Assessement2.viewModel.ReportsVm>();
            builder.Services.AddTransient<Assessement2.views.ReportsPg>();
            builder.Services.AddTransient<Assessement2.views.QueryPg>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            ServiceHelper.Current = app;
            return app;

        }
    }


}
