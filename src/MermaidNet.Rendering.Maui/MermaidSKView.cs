using MermaidNet.Core.Common;
using MermaidNet.Core.Models;
using MermaidNet.Core.Parsing;
using MermaidNet.Core.Rendering;
using MermaidNet.Core.Rendering.Renderers;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace MermaidNet.Rendering.Maui;

/// <summary>
/// A MAUI control that parses and renders a Mermaid diagram natively via SkiaSharp.
/// Supports pan and pinch-to-zoom interaction.
/// </summary>
public class MermaidSKView : SKCanvasView
{
    // ── Bindable Properties ──────────────────────────────────────────────────

    /// <summary>Raw Mermaid diagram source text.</summary>
    public static readonly BindableProperty SourceProperty =
        BindableProperty.Create(nameof(Source), typeof(string), typeof(MermaidSKView),
            defaultValue: null,
            propertyChanged: (b, _, _) => ((MermaidSKView)b).OnSourceChanged());

    /// <summary>The Mermaid theme to use for rendering.</summary>
    public static readonly BindableProperty MermaidThemeProperty =
        BindableProperty.Create(nameof(MermaidTheme), typeof(MermaidTheme), typeof(MermaidSKView),
            defaultValue: MermaidNet.Core.Common.MermaidTheme.Default,
            propertyChanged: (b, _, _) => ((MermaidSKView)b).InvalidateSurface());

    /// <summary>Render scale multiplier (default 1.0).</summary>
    public static readonly BindableProperty RenderScaleProperty =
        BindableProperty.Create(nameof(RenderScale), typeof(float), typeof(MermaidSKView),
            defaultValue: 1f,
            propertyChanged: (b, _, _) => ((MermaidSKView)b).InvalidateSurface());

    /// <summary>Enables pan and pinch-to-zoom gesture handling.</summary>
    public static readonly BindableProperty EnablePanZoomProperty =
        BindableProperty.Create(nameof(EnablePanZoom), typeof(bool), typeof(MermaidSKView),
            defaultValue: true);

    /// <summary>Read-only parse error; <see langword="null"/> when parsing succeeded.</summary>
    public static readonly BindableProperty ParseErrorProperty =
        BindableProperty.Create(nameof(ParseError), typeof(string), typeof(MermaidSKView));

    // ── Property accessors ───────────────────────────────────────────────────

    public string?      Source       { get => (string?)GetValue(SourceProperty);      set => SetValue(SourceProperty, value); }
    public MermaidTheme MermaidTheme { get => (MermaidTheme)GetValue(MermaidThemeProperty); set => SetValue(MermaidThemeProperty, value); }
    public float        RenderScale  { get => (float)GetValue(RenderScaleProperty);   set => SetValue(RenderScaleProperty, value); }
    public bool         EnablePanZoom{ get => (bool)GetValue(EnablePanZoomProperty);  set => SetValue(EnablePanZoomProperty, value); }
    public string?      ParseError   { get => (string?)GetValue(ParseErrorProperty);  set => SetValue(ParseErrorProperty, value); }

    // ── State ────────────────────────────────────────────────────────────────

    private DiagramModel?   _model;
    private readonly SkiaFontCache _fontCache = new();

    // Pan/zoom state
    private SKMatrix _viewMatrix  = SKMatrix.Identity;
    private SKPoint  _panStart;
    private SKMatrix _panStartMatrix;

    // ── Construction ─────────────────────────────────────────────────────────

    public MermaidSKView()
    {
        EnableTouchEvents = true;
        Touch += OnTouch;
    }

    // ── Source change ─────────────────────────────────────────────────────────

    private void OnSourceChanged()
    {
        _model = null;
        ParseError = null;

        if (string.IsNullOrWhiteSpace(Source))
        {
            InvalidateSurface();
            return;
        }

        try
        {
            _model = MermaidParser.Parse(Source);
        }
        catch (Exception ex)
        {
            ParseError = ex.Message;
        }

        InvalidateSurface();
    }

    // ── Painting ──────────────────────────────────────────────────────────────

    protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
    {
        base.OnPaintSurface(e);
        var canvas = e.Surface.Canvas;
        canvas.Clear(SKColors.Transparent);

        if (_model is null) return;

        // Apply pan/zoom transform
        canvas.SetMatrix(_viewMatrix);

        float pixelScale = (float)e.Info.Width / (float)Width * RenderScale;

        var renderCtx = new SkiaRenderContext(
            canvas,
            e.Info.Width  / pixelScale,
            e.Info.Height / pixelScale,
            pixelScale,
            _fontCache);

        var renderer = RendererFactory.GetRenderer(_model.Type);
        if (renderer is null) return;

        var opts = new RenderOptions
        {
            Theme      = MermaidTheme,
            Background = MermaidColor.Transparent,
            Width      = renderCtx.Width,
            Height     = renderCtx.Height,
        };

        _ = renderer.RenderAsync(_model, renderCtx, opts).AsTask();
    }

    // ── Touch / Pan-Zoom ──────────────────────────────────────────────────────

    private void OnTouch(object? sender, SKTouchEventArgs e)
    {
        if (!EnablePanZoom) return;

        switch (e.ActionType)
        {
            case SKTouchAction.Pressed:
                _panStart       = e.Location;
                _panStartMatrix = _viewMatrix;
                break;

            case SKTouchAction.Moved:
                if (e.InContact)
                {
                    var delta = e.Location - _panStart;
                    _viewMatrix = _panStartMatrix.PostConcat(SKMatrix.CreateTranslation(delta.X, delta.Y));
                    InvalidateSurface();
                }
                break;
        }
        e.Handled = true;
    }

    /// <summary>Resets the pan/zoom transform to the default (identity) state.</summary>
    public void ResetView()
    {
        _viewMatrix = SKMatrix.Identity;
        InvalidateSurface();
    }
}
