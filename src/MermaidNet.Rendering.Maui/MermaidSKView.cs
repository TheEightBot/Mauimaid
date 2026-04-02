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

    /// <summary>
    /// Optional custom theme override. When set, overrides <see cref="MermaidTheme"/>
    /// and applies the supplied <see cref="ThemeVariables"/> to all renders.
    /// </summary>
    public static readonly BindableProperty ThemeOverrideProperty =
        BindableProperty.Create(nameof(ThemeOverride), typeof(ThemeVariables), typeof(MermaidSKView),
            propertyChanged: (b, _, _) => ((MermaidSKView)b).InvalidateSurface());

    // ── Property accessors ───────────────────────────────────────────────────

    public string?         Source        { get => (string?)GetValue(SourceProperty);      set => SetValue(SourceProperty, value); }
    public MermaidTheme    MermaidTheme  { get => (MermaidTheme)GetValue(MermaidThemeProperty); set => SetValue(MermaidThemeProperty, value); }
    public float           RenderScale   { get => (float)GetValue(RenderScaleProperty);   set => SetValue(RenderScaleProperty, value); }
    public bool            EnablePanZoom { get => (bool)GetValue(EnablePanZoomProperty);  set => SetValue(EnablePanZoomProperty, value); }
    public string?         ParseError    { get => (string?)GetValue(ParseErrorProperty);  set => SetValue(ParseErrorProperty, value); }
    public ThemeVariables? ThemeOverride { get => (ThemeVariables?)GetValue(ThemeOverrideProperty); set => SetValue(ThemeOverrideProperty, value); }

    // ── State ────────────────────────────────────────────────────────────────

    private DiagramModel?   _model;
    private readonly SkiaFontCache _fontCache = new();

    // Pan/zoom state
    private SKMatrix _viewMatrix  = SKMatrix.Identity;
    private SKPoint  _panStart;
    private SKMatrix _panStartMatrix;

    // Set to true whenever the source changes so the first completed render
    // triggers automatic centering of the diagram in the viewport.
    private bool _needsCentering;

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
        _needsCentering = false;

        if (string.IsNullOrWhiteSpace(Source))
        {
            InvalidateSurface();
            return;
        }

        try
        {
            _model = MermaidParser.Parse(Source);
            _needsCentering = true;
            _viewMatrix = SKMatrix.Identity;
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
            Theme         = MermaidTheme,
            ThemeOverride = ThemeOverride,
            Background    = MermaidColor.Transparent,
            Width         = renderCtx.Width,
            Height        = renderCtx.Height,
        };

        var renderTask = renderer.RenderAsync(_model, renderCtx, opts);

        // Center the diagram in the viewport the first time it is rendered.
        // RenderAsync completes synchronously (ValueTask.FromResult), so the
        // layout result is available immediately after the call.
        if (_needsCentering && renderTask.IsCompleted)
        {
            _needsCentering = false;
            var layout = renderTask.Result;
            CenterOnLayout(layout, e.Info.Width, e.Info.Height, pixelScale);
            // Re-draw with the updated centering matrix.
            canvas.Clear(SKColors.Transparent);
            canvas.SetMatrix(_viewMatrix);
            _ = renderer.RenderAsync(_model, renderCtx, opts);
        }
    }

    /// <summary>
    /// Computes a <see cref="_viewMatrix"/> translation that centers the diagram
    /// content in the physical pixel viewport.
    /// </summary>
    private void CenterOnLayout(
        MermaidNet.Core.Layout.DiagramLayout layout,
        int viewportPixelWidth,
        int viewportPixelHeight,
        float pixelScale)
    {
        var bounds = layout.ContentBounds;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        // Content is drawn in logical units; convert to physical pixels.
        float contentW = bounds.Width  * pixelScale;
        float contentH = bounds.Height * pixelScale;
        float contentX = bounds.X      * pixelScale;
        float contentY = bounds.Y      * pixelScale;

        float tx = (viewportPixelWidth  - contentW) / 2f - contentX;
        float ty = (viewportPixelHeight - contentH) / 2f - contentY;

        _viewMatrix = SKMatrix.CreateTranslation(tx, ty);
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

    /// <summary>
    /// Resets the view and re-centers the diagram in the viewport on the next paint.
    /// </summary>
    public void CenterView()
    {
        _needsCentering = true;
        _viewMatrix = SKMatrix.Identity;
        InvalidateSurface();
    }
}
