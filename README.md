# Avalonia UI Liquid Glass Effect — C# and XAML Demo

Live desktop pixels, refracted through a Liquid Glass surface in **Avalonia UI**.
Move the window, resize it, and tune blur, refraction, chromatic separation and tint
while ordinary Avalonia controls stay interactive.

Built with the published [XamlTemplates.FX.Avalonia 1.0.0-preview.1](https://www.nuget.org/packages/XamlTemplates.FX.Avalonia/1.0.0-preview.1)
NuGet package. This demo uses the **exact same external GLSL shader** as
[WPF-Liquid-Glass-Effect](https://github.com/dragosniamtu/WPF-Liquid-Glass-Effect),
including its original eleven uniform defaults. It does not use the package's
built-in Liquid Glass preset.

**Windows x64 only for this preview.** Avalonia itself supports other platforms;
this package's capture and GPU presentation backend currently requires Windows.
This is an independent community demo, not an official Avalonia or Apple project.

## Run in three commands

Requirements: Windows 10 version 2004 / build 19041 or newer, an x64 machine,
the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), and a GPU
compatible with Avalonia's Windows D3D11/ANGLE compositor. The project pins
Avalonia **12.1.6** and selects x64 automatically.

```powershell
dotnet restore .\Avalonia-Liquid-Glass-Effect.slnx --configfile .\NuGet.Config --locked-mode
dotnet build .\Avalonia-Liquid-Glass-Effect.slnx -c Release --no-restore
dotnet run --project .\DemoApp\DemoApp.csproj -c Release --no-build
```

Or open the solution in Visual Studio and run `DemoApp`.
No private SDK checkout, local package feed, native prebuild or project reference
is required. NuGet supplies the renderer, compiler and compiled pipeline shaders.

Normal launch captures the desktop behind the window. To explore the UI without
screen capture, add `-- --static` to the `dotnet run` command. The **Synthetic
backdrop (no capture)** checkbox switches this at runtime.

## Try the material

- Drag the top bar over a photograph, a browser or another window. Resize from
  any edge and watch the lens distortion near the glass boundary.
- Change the controls on the right. **Reset** restores all original WPF defaults.
  The panel scrolls to expose color, capture and recording controls.
- Enter a tint as `#RRGGBB` and raise **Tint strength** above zero. Incomplete
  values keep the last valid color and show an inline message.
- Type into the note on the left. Edits remain when glass is disabled or retried.
- Edit `DemoApp/Shaders/LiquidGlassSample.glsl`, rebuild, and use **Reload shader /
  retry** to reload the output copy. You can also edit the copied shader beside
  the executable while the app runs. Slider changes need no shader recompilation.

The footer reports runtime state, capture mode, completed texture updates and
the configured frame-rate cap. Texture updates and the cap are **not measured
display FPS**. Runtime errors appear below the controls; the UI remains usable
with a solid material when GPU presentation is unavailable.

## Record a video of the glass

Normal desktop mode excludes the glass window from compatible capture tools to
prevent recursive feedback. To include it in a screen recording:

1. Keep a background window restored, preferably maximized behind the demo.
2. Turn off **Synthetic backdrop**, then scroll to **Screen recording**.
3. Click **Refresh windows**, choose the background window, and check **Enable
   recording mode**. No window is selected automatically or saved between runs.
4. Wait for `Active` with no error, then record with your usual tool.

Only the selected window supplies pixels. Areas outside its bounds use padding.
If the source closes or is minimized, restore it or choose another source and
click **Reload shader / retry**. A lost selection never silently switches to the
desktop. Uncheck recording mode explicitly to return to desktop capture.
Windows can show a capture indicator; protected content can appear blank.

## How to use the package in your own Avalonia app

Use the same target framework and package versions as [DemoApp.csproj](DemoApp/DemoApp.csproj).
The material is a content control behind normal Avalonia XAML:

```xml
<fx:GlassPanel x:Name="Material"
              xmlns:fx="clr-namespace:XamlTemplates.FX.Avalonia;assembly=XamlTemplates.FX.Avalonia"
              UseStaticBackdrop="False">
    <TextBox Text="Your normal Avalonia content" />
</fx:GlassPanel>
```

The demo constructs a `GlslShaderEffectParameters` with an absolute path and
explicitly supplies every custom uniform in [ShaderOptions.cs](DemoApp/ShaderOptions.cs):

```csharp
var shader = new GlslShaderEffectParameters(shaderPath);
shader.Set("refractionStrength", 1f);
// Set the remaining ten uniforms; see ShaderOptions.cs and ShaderTuningModel.cs.
Material.Options = new GlassOptions { Effect = shader, FpsCap = 60 };
```

`@fx` comments document defaults; they do not supply runtime uniform values.
Assign fresh options when controls change. Let the package handle capture,
rendering and resize. Await `GlassPanel.DisposeAsync()` before closing the host;
[MainWindow.axaml.cs](DemoApp/MainWindow.axaml.cs) shows that lifecycle.

See [architecture and platform limits](docs/architecture.md) for the responsibilities
of the demo and the package.

## Verify the demo

```powershell
./tools/Verify.ps1
```

This verifies the original shader's SHA-256, public dependency pins, locked
restore, Release build and model behavior. It then opens bounded **synthetic-only**
GPU and software-fallback checks. No desktop or foreign window is captured.
Reports go to ignored `artifacts/`. Use `-SkipGpu` for CI or a machine without a
usable compositor. The included Windows CI does this; it does not claim GPU or
live-capture validation. The shader identity check intentionally fails if you
experiment with the source file; restore the original to run the baseline checks.

## Provenance and licenses

The GLSL file is copied byte-for-byte from WPF sample commit
[`5351f7c`](https://github.com/dragosniamtu/WPF-Liquid-Glass-Effect/tree/5351f7c1854a241c04739cd485acb9946d7f370f).
The original direction is AmirHossein Aghajari's
[Liquid Glass: iOS Effect Explanation](https://medium.com/@aghajari/liquid-glass-ios-effect-explanation-dabadd6414ae).
The WPF sample adapted it to a full-window lens and host-provided capture.

Demo-owned code is under [MIT](LICENSE). The NuGet binaries have their own
Community Binary License. **The tutorial-derived shader retains the existing
third-party rights limitations**; MIT does not grant rights the contributors do
not own. Read [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) before redistribution.

Feedback from the Avalonia community is welcome. For rendering reports, include
Windows and GPU details, display scaling, capture mode, the footer state, and
steps to reproduce. Please keep private desktop content out of recordings.
