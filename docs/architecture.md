# Demo architecture

`MainWindow.axaml` contains ordinary Avalonia controls inside the package's
`GlassPanel`. The left side leaves a large clear area for the glass; the right
side is a scrollable control panel. Foreground UI stays on Avalonia's normal path.

| File | Responsibility |
| --- | --- |
| `ShaderTuningModel.cs` | Public WPF sample's numeric ranges, defaults, reset and tint validation, adapted to Avalonia's Color type |
| `ShaderOptions.cs` | Converts current controls to all eleven external GLSL uniforms and a fresh `GlassOptions` snapshot |
| `RecordingCaptureModel.cs` | Public WPF sample's Win32 window listing and explicit session-only selection; never captures pixels itself |
| `MainWindow.axaml.cs` | Coalesces parameter updates on the dispatcher, reports state, controls the window and awaits material disposal |
| `Shaders/LiquidGlassSample.glsl` | Byte-for-byte WPF external shader; full-window radial refraction and Gaussian channel sampling |
| `DemoChecks.cs` | Bounded consumer checks using synthetic input; model checks can run without opening a window |

The published NuGet package exclusively owns native capture, shader compilation,
D3D11 rendering, resize/move scheduling, shared-texture import and fallback.
There are no private source references or native build steps in this repository.

## Capture modes

`UseStaticBackdrop = true` uses the package's synthetic texture and never captures
the desktop. With it set to false, `CaptureSourceWindow = 0` means desktop capture;
an explicitly selected nonzero HWND means selected-window capture only.
The recording model keeps the selected handle after selection loss. It only
restores zero when the user explicitly disables recording mode.

The demo does not persist handles, window titles, notes or tuning values. It does
not record video or upload pixels. The UI lists visible, restored, non-cloaked
foreign top-level windows so the user can choose a recording backdrop.

## Platform and validation limits

The 1.0.0-preview.1 adapter targets Avalonia 12.1.6, .NET 10, Windows build 19041+
and x64. GPU presentation requires an appropriate Windows compositor. Software
rendering uses solid fallback. Avalonia being cross-platform does not make this
FX backend cross-platform.

Automated checks prove shader compilation, advancing GPU texture updates after
resize and tuning, content retention, fallback/recovery and awaited disposal.
They do not measure display FPS, prove frame-perfect smoothness, or qualify live
capture on every GPU/display combination. Interactive movement and resizing
remain useful manual checks on the target machine.

The custom title bar uses Avalonia 12's `WindowDecorations="BorderOnly"` with an
extended client area. Avalonia 12 removed `ExtendClientAreaChromeHints`; see the
[official migration notes](https://docs.avaloniaui.net/docs/avalonia12-breaking-changes).
