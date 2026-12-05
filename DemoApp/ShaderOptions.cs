using XamlTemplates.FX;

namespace DemoApp;

internal static class ShaderOptions
{
    public static GlassOptions Create(ShaderTuningModel model, uint fps, IntPtr captureSource)
    {
        var shader = new GlslShaderEffectParameters(Path.Combine(AppContext.BaseDirectory, "Shaders", "LiquidGlassSample.glsl"));
        foreach (NumericSetting setting in model.GeometryControls.Concat(model.OpticsControls).Concat(model.ColorControls))
            shader.Set(setting.UniformName, (float)setting.Value);
        var color = model.TintColor;
        shader.Set("tintColor", System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B));
        return new GlassOptions
        {
            Effect = shader,
            CornerRadius = (float)model.CornerRadius.Value,
            FpsCap = fps,
            CaptureSourceWindow = captureSource
        };
    }
}
