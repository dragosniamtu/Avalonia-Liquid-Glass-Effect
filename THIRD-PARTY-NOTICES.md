# Third-Party Notices

## Public WPF sample source

The shader is copied unchanged from dragosniamtu/WPF-Liquid-Glass-Effect,
commit 5351f7c1854a241c04739cd485acb9946d7f370f. Its SHA-256 is
948FCE85F89CADA2BC4CFE2B309ACD5FE6021760CFD6CAC431CB379698AB838A.
ShaderTuningModel.cs is adapted from that public sample for Avalonia's Color type.
RecordingCaptureModel.cs is reused from that public sample. Its MIT copyright
notice is retained in LICENSE. The complete original WPF notices are preserved
in docs/WPF-THIRD-PARTY-NOTICES.md; historical WPF/video sections in that archived
notice do not describe files shipped in this Avalonia demo.

The original shader notice below is preserved verbatim. References to the WPF
adaptation and preview.3 describe its history. Here, ShaderOptions.cs explicitly
supplies the same eleven defaults to the Avalonia package.

## Original tutorial and external shader adaptation

The historical glass shader direction comes from AmirHossein Aghajari,
“Liquid Glass: iOS Effect Explanation,” Medium, November 24, 2025:

https://medium.com/@aghajari/liquid-glass-ios-effect-explanation-dabadd6414ae

`DemoApp/Shaders/LiquidGlassSample.glsl` preserves the tutorial-inspired
radial refraction, chromatic separation, and Gaussian sampling used by the
earlier prototype. The sample was adapted for XamlTemplates.FX.Wpf on
September 13, 2026:

- the captured window determines lens size and center instead of a fixed
  120 × 80 lens centered on the mouse;
- the SDK supplies `uv`, `u_resolution`, and `u_textures[0]`;
- configurable uniforms document recommended defaults through `@fx` comments;
  the preview.3 application supplies their values explicitly from XAML;
- the full shader remains a separate application file, outside the NuGet binary
  package and independent of the package's current built-in Liquid Glass effect.

The SDK handles capture and rendering; this is an adaptation of the earlier
sample to the package, not the original author's SDK integration. The article
text and its images are not copied into this repository by this update.

Attribution is not a license grant. No explicit code-redistribution grant was
identified in the referenced article during the earlier review; this is not
a definitive legal determination of the author's permissions. This repository's
MIT license covers rights its contributors can grant, not third-party rights they
do not own. Obtain appropriate permission or legal review before redistributing
the tutorial-derived shader. This notice is not a claim of legal clearance.

## XamlTemplates.FX.Avalonia NuGet package

This demo consumes XamlTemplates.FX.Avalonia 1.0.0-preview.1 from
https://www.nuget.org/packages/XamlTemplates.FX.Avalonia/1.0.0-preview.1.
Its compiled components use the included XamlTemplates FX Community Binary
License, independently of this repository's MIT license. Keep the package's
binary and upstream glslang / SPIRV-Cross notices with distributions as required.
No private SDK source or pipeline implementation is included here.

## Avalonia and other packages

Avalonia UI and the other NuGet dependencies retain their respective licenses.
Package references and locked dependencies identify the components used.
This repository is an independent community demo and is not affiliated with,
sponsored by, or endorsed by the Avalonia team.

## Apple

Apple and Liquid Glass are names associated with Apple Inc. This sample is a
Windows approximation using public APIs, not Apple's implementation. This
repository is not affiliated with, sponsored by, or endorsed by Apple Inc.