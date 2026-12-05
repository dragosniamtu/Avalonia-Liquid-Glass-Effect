using Avalonia;

namespace DemoApp;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        LaunchOptions options = LaunchOptions.Parse(args);
        if (options.CheckModel) return DemoChecks.CheckModel(options.Report!);
        App.Options = options;
        var builder = AppBuilder.Configure<App>().UsePlatformDetect();
        if (options.Software)
            builder.With(new Win32PlatformOptions { RenderingMode = [Win32RenderingMode.Software] });
        return builder.StartWithClassicDesktopLifetime(args);
    }
}

internal sealed record LaunchOptions(bool Static, bool Software, bool SmokeTest, bool CheckModel, string? Report)
{
    public static LaunchOptions Parse(string[] args)
    {
        bool smoke = args.Contains("--smoke-test");
        bool model = args.Contains("--check-model");
        int index = Array.IndexOf(args, "--report");
        string? report = index >= 0 && index + 1 < args.Length ? Path.GetFullPath(args[index + 1]) : null;
        if ((smoke || model) && report is null)
            throw new ArgumentException("Automated checks require --report <path>.");
        return new(args.Contains("--static") || smoke, args.Contains("--software"), smoke, model, report);
    }
}
