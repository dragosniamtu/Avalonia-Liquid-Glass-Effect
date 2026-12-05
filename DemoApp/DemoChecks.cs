using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using XamlTemplates.FX;
using XamlTemplates.FX.Avalonia;

namespace DemoApp;

// Small, bounded consumer checks. GPU runs always use synthetic input.
internal static class DemoChecks
{
    public static int CheckModel(string report)
    {
        var checks = new List<string>();
        try
        {
            var model = new ShaderTuningModel();
            var options = ShaderOptions.Create(model, 60, IntPtr.Zero);
            var shader = (GlslShaderEffectParameters)options.Effect;
            string source = File.ReadAllText(shader.Source);
            Assert(shader.Uniforms.Count == 11, "All eleven external uniforms are supplied.", checks);
            foreach (var setting in model.GeometryControls.Concat(model.OpticsControls).Concat(model.ColorControls))
            {
                var match = Regex.Match(source, $@"uniform float {setting.UniformName};\s*// @fx default=([\d.]+)");
                Assert(match.Success && Math.Abs(float.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) - shader.Uniforms[setting.UniformName].X) < 0.00001,
                    $"Shader default matches: {setting.UniformName}.", checks);
            }
            model.TintHex = "#80C8FF";
            var valid = model.TintColor;
            model.TintHex = "#80";
            Assert(model.HasTintError && model.TintColor == valid, "Incomplete tint preserves the last valid color.", checks);
            model.BlurRadius.Value = 3;
            model.RefractionStrength.Value = double.NaN;
            Assert(model.RefractionStrength.Value == 1, "Nonfinite slider input is ignored.", checks);
            model.Reset();
            Assert(model.BlurRadius.Value == 0.2 && model.TintHex == "#FFFFFF" && !model.HasTintError,
                "Reset restores numeric and tint defaults.", checks);
            var capture = new RecordingCaptureModel();
            capture.IsRecording = true;
            Assert(!capture.IsRecording && capture.SelectedWindow is null, "Capture requires explicit source selection.", checks);
            capture.SelectedWindow = new(new IntPtr(123), 456, "Synthetic test selection");
            capture.IsRecording = true;
            capture.SelectedWindow = null;
            Assert(capture.IsRecording && capture.CaptureSourceWindow == new IntPtr(123), "Losing selection never switches to desktop capture.", checks);
            capture.IsRecording = false;
            Assert(capture.CaptureSourceWindow == IntPtr.Zero, "Explicitly disabling recording restores desktop mode.", checks);
            Write(report, true, checks, null);
            return 0;
        }
        catch (Exception ex) { Write(report, false, checks, ex.ToString()); return 1; }
    }

    public static async Task RunWindowAsync(MainWindow window, LaunchOptions options)
    {
        var checks = new List<string>();
        var material = window.FindControl<GlassPanel>("Material")!;
        var draft = window.FindControl<TextBox>("Draft")!;
        bool passed = false;
        string? error = null;
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(40));
        try
        {
            Assert(material.UseStaticBackdrop, "No-live synthetic input is enabled.", checks);
            draft.Text = "Keep this edit through resize, material changes and retry.";
            string expected = draft.Text;
            if (options.Software)
            {
                await Until(() => material.RuntimeState == GlassRuntimeState.SolidFallback, material, deadline.Token);
                Assert(material.LastError.Length > 0, "Software renderer exposes a diagnostic and solid material.", checks);
            }
            else
            {
                await Until(() => material.RuntimeState == GlassRuntimeState.Active && material.PresentedFrameCount > 2, material, deadline.Token);
                Assert(material.LastError.Length == 0, "Original external GLSL compiles and presents on the GPU.", checks);
                ulong before = material.PresentedFrameCount;
                for (int i = 0; i < 12; i++)
                {
                    window.Width = 1080 + i * 7;
                    window.Height = 760 + i * 3;
                    await Task.Delay(45, deadline.Token);
                }
                await Until(() => material.RuntimeState == GlassRuntimeState.Active && material.PresentedFrameCount > before, material, deadline.Token);
                Assert(material.LastError.Length == 0, "Presentation continues after repeated resizing.", checks);
                before = material.PresentedFrameCount;
                window.Tuning.BlurRadius.Value = 2;
                window.Tuning.TintHex = "#80C8FF";
                window.Tuning.TintStrength.Value = 0.15;
                await Until(() => material.Options.Effect is GlslShaderEffectParameters shader
                    && shader.Uniforms["blurRadius"].X == 2f
                    && shader.Uniforms["tintStrength"].X == 0.15f
                    && Math.Abs(shader.Uniforms["tintColor"].X - 128f / 255f) < 0.00001f,
                    material, deadline.Token);
                Assert(true, "Tuning notifications apply the options through the UI dispatcher.", checks);
                before = material.PresentedFrameCount;
                await Until(() => material.PresentedFrameCount > before, material, deadline.Token);
                Assert(material.RuntimeState == GlassRuntimeState.Active && material.LastError.Length == 0,
                    "Uniform changes preserve active rendering.", checks);
            }
            material.EffectsEnabled = false;
            await Until(() => material.RuntimeState == GlassRuntimeState.Disabled, material, deadline.Token);
            Assert(draft.Text == expected, "Solid mode keeps editable content.", checks);
            material.EffectsEnabled = true;
            var target = options.Software ? GlassRuntimeState.SolidFallback : GlassRuntimeState.Active;
            await Until(() => material.RuntimeState == target, material, deadline.Token);
            material.Retry();
            await Until(() => material.RuntimeState == target, material, deadline.Token);
            Assert(draft.Text == expected, "Retry and re-enable keep editable content.", checks);
            if (!options.Software)
            {
                material.Options = new GlassOptions { Effect = new GlslShaderEffectParameters(Path.Combine(AppContext.BaseDirectory, "missing-test-shader.glsl")) };
                await Until(() => material.RuntimeState == GlassRuntimeState.SolidFallback, material, deadline.Token);
                Assert(material.LastError.Length > 0 && draft.Text == expected, "Missing shader reports an error without losing content.", checks);
                window.Tuning.Reset();
                window.ApplyOptions();
                material.Retry();
                await Until(() => material.RuntimeState == GlassRuntimeState.Active, material, deadline.Token);
                Assert(material.LastError.Length == 0, "Restored shader recovers from fallback.", checks);
            }
            await material.DisposeAsync();
            Assert(material.RuntimeState == GlassRuntimeState.Detached, "Async disposal releases the material before window close.", checks);
            passed = true;
        }
        catch (Exception ex) { error = ex.ToString(); }
        finally
        {
            Write(options.Report!, passed, checks, error);
            Environment.ExitCode = passed ? 0 : 1;
            window.Close();
        }
    }

    private static async Task Until(Func<bool> condition, GlassPanel material, CancellationToken token)
    {
        var elapsed = Stopwatch.StartNew();
        while (!condition())
        {
            if (elapsed.Elapsed > TimeSpan.FromSeconds(15))
                throw new TimeoutException($"Expected state not reached. {material.RuntimeState}: {material.LastError}");
            await Task.Delay(40, token);
        }
        // Let queued compositor/session transitions finish before the next assertion.
        await Task.Delay(80, token);
    }

    private static void Assert(bool condition, string description, List<string> checks)
    {
        if (!condition) throw new InvalidOperationException(description);
        checks.Add(description);
    }

    private static void Write(string path, bool passed, List<string> checks, string? error)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(new { passed, checks, error }, new JsonSerializerOptions { WriteIndented = true }));
    }
}
