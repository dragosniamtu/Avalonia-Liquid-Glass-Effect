using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace DemoApp;

public partial class MainWindow : Window
{
    internal ShaderTuningModel Tuning { get; } = new();
    private readonly RecordingCaptureModel recording = new();
    private readonly DispatcherTimer statusTimer;
    private bool initialized, updateQueued, closing, readyToClose;

    public MainWindow() : this(new(false, false, false, false, null)) { }

    internal MainWindow(LaunchOptions options)
    {
        InitializeComponent();
        DataContext = Tuning;
        RecordingPanel.DataContext = recording;
        StaticToggle.IsChecked = options.Static;
        foreach (var setting in Tuning.GeometryControls.Concat(Tuning.OpticsControls).Concat(Tuning.ColorControls))
            setting.PropertyChanged += SettingChanged;
        Tuning.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(Tuning.TintColor)) QueueOptions(); };
        recording.PropertyChanged += (_, e) => { if (e.PropertyName == nameof(recording.CaptureSourceWindow)) QueueOptions(); };
        initialized = true;
        ApplyOptions();
        ApplyMaterialMode();
        statusTimer = new DispatcherTimer(TimeSpan.FromMilliseconds(250), DispatcherPriority.Background, (_, _) => UpdateStatus());
        Closing += DisposeBeforeClose;
        Opened += async (_, _) =>
        {
            statusTimer.Start();
            if (options.SmokeTest) await DemoChecks.RunWindowAsync(this, options);
        };
    }

    private void SettingChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NumericSetting.Value)) QueueOptions();
    }

    private void QueueOptions()
    {
        if (!initialized || closing || updateQueued) return;
        updateQueued = true;
        Dispatcher.UIThread.Post(() =>
        {
            updateQueued = false;
            if (!closing) ApplyOptions();
        }, DispatcherPriority.Background);
    }

    internal void ApplyOptions()
    {
        uint cap = RateChoice.SelectedIndex switch { 0 => 15u, 1 => 30u, _ => 60u };
        Material.Options = ShaderOptions.Create(Tuning, cap, recording.CaptureSourceWindow);
        Material.CornerRadius = new CornerRadius(Tuning.CornerRadius.Value);
    }

    private void MaterialChanged(object? sender, RoutedEventArgs e)
    {
        if (initialized) ApplyMaterialMode();
    }

    private void ApplyMaterialMode()
    {
        Material.UseStaticBackdrop = StaticToggle.IsChecked == true;
        Material.EffectsEnabled = EffectsToggle.IsChecked == true;
        RecordingPanel.IsEnabled = !Material.UseStaticBackdrop;
        UpdateStatus();
    }

    private void RateChanged(object? sender, SelectionChangedEventArgs e) => QueueOptions();
    private void RetryMaterial(object? sender, RoutedEventArgs e) => Material.Retry();

    private void UpdateStatus()
    {
        string mode = Material.UseStaticBackdrop ? "Synthetic backdrop" : recording.IsRecording ? "Selected window" : "Live desktop";
        StatusText.Text = $"{Material.RuntimeState}  ·  {mode}  ·  {Material.PresentedFrameCount:N0} texture updates  ·  {Material.Options.FpsCap} FPS cap";
        ErrorText.Text = Material.LastError;
        ErrorText.IsVisible = Material.LastError.Length > 0;
    }

    private void DragWindow(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.ClickCount == 2) ToggleMaximize();
        else BeginMoveDrag(e);
    }
    private void ToggleMaximize() => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    private void MinimizeWindow(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void MaximizeWindow(object? sender, RoutedEventArgs e) => ToggleMaximize();
    private void CloseWindow(object? sender, RoutedEventArgs e) => Close();

    private async void DisposeBeforeClose(object? sender, WindowClosingEventArgs e)
    {
        if (readyToClose) return;
        e.Cancel = true;
        if (closing) return;
        closing = true;
        statusTimer.Stop();
        try { await Material.DisposeAsync(); }
        finally
        {
            readyToClose = true;
            Dispatcher.UIThread.Post(Close);
        }
    }
}
