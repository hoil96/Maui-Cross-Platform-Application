global using SQLite;
global using static System.Console;
global using System.Globalization;
global using System.Collections.ObjectModel;

public static class ServiceHelper
{
    public static MauiApp Current { get; set; } = null!;
    public static IServiceProvider Services => Current.Services;
    public static T GetService<T>() => Services.GetRequiredService<T>();
}