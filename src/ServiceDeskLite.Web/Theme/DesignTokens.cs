using System.Text;

namespace ServiceDeskLite.Web.Theme;

/// <summary>
/// The single source for every visual constant in the web layer: the palettes MudBlazor
/// renders, and the scales the component stylesheets consume as CSS custom properties.
/// A colour, spacing, radius, or elevation value that is not defined here does not belong
/// in a stylesheet.
/// Colour-bearing tokens live in a <see cref="Scheme"/> with a light and a dark instance;
/// one emitter walks both, so a token cannot exist in one theme and be forgotten in the
/// other.
/// </summary>
public static class DesignTokens
{
    /// <summary>Foreground, background, and border of a semantic chip, kept together so a status cannot own three colours that drift apart.</summary>
    public sealed record ChipColors(string Foreground, string Background, string Border);

    /// <summary>A dashboard tile's accent: saturated enough to carry an icon, unlike the muted chip set.</summary>
    public sealed record AccentColors(string Foreground, string Surface);

    public sealed record SurfaceColors(
        string Background,
        string Default,
        string Muted,
        string Sunken,
        string Translucent,
        string AppBar,
        string Drawer,
        string Scrim);

    public sealed record LineColors(
        string Default,
        string Strong,
        string Subtle,
        string Focus,
        string Emphasis);

    public sealed record TextColors(
        string Primary,
        string Secondary,
        string Subtle,
        string OnAccent,
        string Body,
        string Label);

    /// <summary>Icons sit a shade lighter than the text they accompany, and darken as a row is hovered or selected.</summary>
    public sealed record IconColors(
        string Default,
        string Hover,
        string Strong);

    public sealed record BrandColors(
        string Primary,
        string PrimaryHover,
        string Secondary,
        string Info,
        string Success,
        string Warning,
        string Error);

    public sealed record ElevationShadows(
        string Raised,
        string Card,
        string Overlay,
        string Modal,
        string InsetHighlight);

    /// <summary>
    /// Workflow status and priority, as the queue, the board, and the ticket detail all
    /// render them. <c>StatusResolved</c> and <c>StatusClosed</c> deliberately share one
    /// set: both mean "no longer open".
    /// </summary>
    public sealed record ChipSet(
        ChipColors StatusNew,
        ChipColors StatusTriaged,
        ChipColors StatusInProgress,
        ChipColors StatusWaiting,
        ChipColors StatusResolved,
        ChipColors StatusClosed,
        ChipColors PriorityLow,
        ChipColors PriorityMedium,
        ChipColors PriorityHigh,
        ChipColors PriorityCritical,
        ChipColors Category,
        ChipColors Neutral,
        ChipColors Detail);

    /// <summary>Named after the tone a tile carries, so a tile cannot be "the blue one".</summary>
    public sealed record AccentSet(
        AccentColors Neutral,
        AccentColors Info,
        AccentColors Highlight,
        AccentColors Caution,
        AccentColors Critical,
        AccentColors Positive);

    /// <summary>Every colour-bearing token of one theme. What is not in here does not vary between light and dark.</summary>
    public sealed record Scheme(
        SurfaceColors Surface,
        LineColors Line,
        TextColors Text,
        IconColors Icon,
        BrandColors Brand,
        ElevationShadows Elevation,
        string FocusRing,
        string ActionDefault,
        string DrawerText,
        ChipSet Chips,
        AccentSet Accents);

    public static class Space
    {
        public const string X1 = "4px";
        public const string X2 = "8px";
        public const string X3 = "16px";
        public const string X4 = "24px";
    }

    /// <summary>
    /// One radius per class, as the Goldbarth design system sets it: <c>Small</c> for tags,
    /// badges and chips, <c>Medium</c> for every surface. Dots are round and say so with
    /// <c>50%</c> where they are drawn.
    /// </summary>
    public static class Radius
    {
        public const string Small = "2px";
        public const string Medium = "4px";
    }

    // IBM Plex Sans for content, IBM Plex Mono for technical information (labels, ids,
    // dates, counts). Self-hosted subsets under wwwroot/fonts, declared in app.css.
    public const string FontSans = "\"IBM Plex Sans\", system-ui, sans-serif";
    public const string FontMono = "\"IBM Plex Mono\", ui-monospace, monospace";

    // Text selection sits on the strong teal project surface in both themes: the design
    // system keeps that surface identical in light and dark as its recognition mark.
    public const string SelectionBackground = "#0e3c36";
    public const string SelectionText = "#f5f5f5";

    public const string MaxWidth = "1660px";
    public const string ContentMaxWidth = "1520px";

    public static Scheme Light { get; } = BuildLight();

    public static Scheme Dark { get; } = BuildDark();

    // Values from the Goldbarth design system (v2). Its roles map onto ours as follows:
    // bg -> Background, surface -> Default/Muted, text / text-secondary / text-tertiary ->
    // Primary / Body+Secondary / Subtle, line / line-soft -> Default+Strong / Subtle,
    // accent -> Primary, Info, Label. The system has no danger or warning role; Error is
    // derived to meet 4.5:1 on bg, Warning reuses the amber hue.
    private static Scheme BuildLight()
    {
        var brand = new BrandColors(
            Primary: "#0d6457",
            PrimaryHover: "#083f37",
            Secondary: "#5f6767",
            Info: "#0d6457",
            Success: "#0b5247",
            Warning: "#8f5c0e",
            Error: "#a8322a");

        var text = new TextColors(
            Primary: "#141718",
            Secondary: "#3e4546",
            Subtle: "#5f6767",
            OnAccent: "#ffffff",
            Body: "#3e4546",
            Label: "#0d6457");

        return new Scheme(
            Surface: new SurfaceColors(
                Background: "#f4f6f5",
                Default: "#f4f6f5",
                Muted: "#eaeeed",
                Sunken: "#eaeeed",
                Translucent: "rgba(244, 246, 245, 0.96)",
                AppBar: "rgba(244, 246, 245, 0.92)",
                Drawer: "#f4f6f5",
                Scrim: "rgba(0, 0, 0, 0.4)"),
            Line: new LineColors(
                Default: "#a9b3b0",
                Strong: "#a9b3b0",
                Subtle: "#dde3e1",
                Focus: brand.Primary,
                Emphasis: "#8c9794"),
            Text: text,
            Icon: new IconColors(
                Default: text.Subtle,
                Hover: text.Secondary,
                Strong: text.Primary),
            Brand: brand,
            // Rows, rules and numbers instead of boxes and shadows: only what floats above
            // the page (menus, dialogs) keeps a shadow.
            Elevation: new ElevationShadows(
                Raised: "none",
                Card: "none",
                Overlay: "0 12px 32px rgba(20, 23, 24, 0.14)",
                Modal: "0 12px 32px rgba(20, 23, 24, 0.2)",
                InsetHighlight: "none"),
            FocusRing: brand.Primary,
            ActionDefault: text.Subtle,
            DrawerText: text.Secondary,
            Chips: BuildLightChips(),
            Accents: BuildAccents(
                neutral: new AccentColors(text.Secondary, "#eaeeed"),
                teal: new AccentColors(brand.Primary, "#e2efec"),
                caution: new AccentColors(brand.Warning, "#f6ede0"),
                critical: new AccentColors(brand.Error, "#fbecea")));
    }

    private static ChipSet BuildLightChips()
    {
        // One status colour; the word carries the state. Open states wear the teal tag,
        // a paused state is neutral, a finished one steps back to the rest tone.
        var teal = new ChipColors("#0d6457", "#e2efec", "#b3d4cc");
        var neutral = new ChipColors("#3e4546", "#eaeeed", "#a9b3b0");
        var rest = new ChipColors("#5f6767", "#f4f6f5", "#dde3e1");
        var danger = new ChipColors("#a8322a", "#fbecea", "#efc4bf");

        return new ChipSet(
            StatusNew: teal,
            StatusTriaged: teal,
            StatusInProgress: teal,
            StatusWaiting: neutral,
            StatusResolved: rest,
            StatusClosed: rest,
            PriorityLow: rest,
            PriorityMedium: neutral,
            PriorityHigh: teal,
            PriorityCritical: danger,
            Category: neutral,
            Neutral: neutral,
            Detail: teal);
    }

    private static Scheme BuildDark()
    {
        var brand = new BrandColors(
            Primary: "#71e2ca",
            PrimaryHover: "#a6f0e0",
            Secondary: "#a3a3a3",
            Info: "#71e2ca",
            Success: "#71e2ca",
            Warning: "#efb86b",
            Error: "#f2a097");

        var text = new TextColors(
            Primary: "#f5f5f5",
            Secondary: "#cecece",
            Subtle: "#a3a3a3",
            // Text on the bright teal: the light ground colour reads 11.5:1 there, white does not.
            OnAccent: "#141718",
            Body: "#cecece",
            Label: "#71e2ca");

        return new Scheme(
            Surface: new SurfaceColors(
                Background: "#141718",
                Default: "#1a1e1f",
                Muted: "#1a1e1f",
                Sunken: "#141718",
                Translucent: "rgba(26, 30, 31, 0.96)",
                AppBar: "rgba(20, 23, 24, 0.92)",
                Drawer: "#141718",
                Scrim: "rgba(0, 0, 0, 0.6)"),
            Line: new LineColors(
                Default: "#282e2e",
                Strong: "#46514e",
                Subtle: "#282e2e",
                Focus: brand.Primary,
                Emphasis: "#63706d"),
            Text: text,
            Icon: new IconColors(
                Default: text.Subtle,
                Hover: text.Secondary,
                Strong: text.Primary),
            Brand: brand,
            Elevation: new ElevationShadows(
                Raised: "none",
                Card: "none",
                Overlay: "0 12px 32px rgba(0, 0, 0, 0.5)",
                Modal: "0 12px 32px rgba(0, 0, 0, 0.6)",
                InsetHighlight: "none"),
            FocusRing: brand.Primary,
            ActionDefault: text.Subtle,
            DrawerText: text.Secondary,
            Chips: BuildDarkChips(),
            Accents: BuildAccents(
                neutral: new AccentColors(text.Secondary, "#1a1e1f"),
                teal: new AccentColors(brand.Primary, "#0e3c36"),
                caution: new AccentColors(brand.Warning, "#2b2419"),
                critical: new AccentColors(brand.Error, "#2c1d1b")));
    }

    private static ChipSet BuildDarkChips()
    {
        var teal = new ChipColors("#71e2ca", "#0e3c36", "#0e3c36");
        var neutral = new ChipColors("#cecece", "#1a1e1f", "#46514e");
        var rest = new ChipColors("#a3a3a3", "#141718", "#282e2e");
        var danger = new ChipColors("#f2a097", "#2c1d1b", "#5c3430");

        return new ChipSet(
            StatusNew: teal,
            StatusTriaged: teal,
            StatusInProgress: teal,
            StatusWaiting: neutral,
            StatusResolved: rest,
            StatusClosed: rest,
            PriorityLow: rest,
            PriorityMedium: neutral,
            PriorityHigh: teal,
            PriorityCritical: danger,
            Category: neutral,
            Neutral: neutral,
            Detail: teal);
    }

    // Teal points; amber and red are kept for caution and harm. Info, highlight and
    // positive are one tone on purpose: the label beside the number carries the meaning.
    private static AccentSet BuildAccents(
        AccentColors neutral, AccentColors teal, AccentColors caution, AccentColors critical) =>
        new(
            Neutral: neutral,
            Info: teal,
            Highlight: teal,
            Caution: caution,
            Critical: critical,
            Positive: teal);

    /// <summary>
    /// Renders the tokens as CSS custom properties: the shared scales and the light
    /// scheme on <c>:root</c>, the dark scheme as overrides under <c>:root.sdl-dark</c>.
    /// The class is set on <c>&lt;html&gt;</c> by the theme script before first paint.
    /// </summary>
    public static string RootCss { get; } = BuildRootCss();

    private static string BuildRootCss()
    {
        var css = new StringBuilder(":root{color-scheme:light;");

        css.Append($"--sdl-space-1:{Space.X1};")
            .Append($"--sdl-space-2:{Space.X2};")
            .Append($"--sdl-space-3:{Space.X3};")
            .Append($"--sdl-space-4:{Space.X4};")
            .Append($"--sdl-radius-sm:{Radius.Small};")
            .Append($"--sdl-radius-md:{Radius.Medium};")
            .Append($"--sdl-font-sans:{FontSans};")
            .Append($"--sdl-font-mono:{FontMono};")
            .Append($"--sdl-selection-bg:{SelectionBackground};")
            .Append($"--sdl-selection-text:{SelectionText};")
            .Append($"--sdl-max-width:{MaxWidth};")
            .Append($"--sdl-content-max-width:{ContentMaxWidth};");

        AppendScheme(css, Light);
        css.Append('}');

        css.Append(":root.sdl-dark{color-scheme:dark;");
        AppendScheme(css, Dark);
        css.Append('}');

        return css.ToString();
    }

    // The one code path that turns a scheme into properties. Light and dark cannot
    // diverge in which tokens they define, only in the values.
    private static void AppendScheme(StringBuilder css, Scheme scheme)
    {
        css.Append($"--sdl-elevation-raised:{scheme.Elevation.Raised};")
            .Append($"--sdl-elevation-card:{scheme.Elevation.Card};")
            .Append($"--sdl-elevation-overlay:{scheme.Elevation.Overlay};")
            .Append($"--sdl-elevation-modal:{scheme.Elevation.Modal};")
            .Append($"--sdl-elevation-inset-highlight:{scheme.Elevation.InsetHighlight};")
            .Append($"--sdl-background:{scheme.Surface.Background};")
            .Append($"--sdl-surface:{scheme.Surface.Default};")
            .Append($"--sdl-surface-muted:{scheme.Surface.Muted};")
            .Append($"--sdl-surface-sunken:{scheme.Surface.Sunken};")
            .Append($"--sdl-surface-translucent:{scheme.Surface.Translucent};")
            .Append($"--sdl-surface-appbar:{scheme.Surface.AppBar};")
            .Append($"--sdl-surface-drawer:{scheme.Surface.Drawer};")
            .Append($"--sdl-scrim:{scheme.Surface.Scrim};")
            .Append($"--sdl-line:{scheme.Line.Default};")
            .Append($"--sdl-line-strong:{scheme.Line.Strong};")
            .Append($"--sdl-line-subtle:{scheme.Line.Subtle};")
            .Append($"--sdl-line-focus:{scheme.Line.Focus};")
            .Append($"--sdl-line-emphasis:{scheme.Line.Emphasis};")
            .Append($"--sdl-icon:{scheme.Icon.Default};")
            .Append($"--sdl-icon-hover:{scheme.Icon.Hover};")
            .Append($"--sdl-icon-strong:{scheme.Icon.Strong};")
            .Append($"--sdl-text:{scheme.Text.Primary};")
            .Append($"--sdl-text-muted:{scheme.Text.Secondary};")
            .Append($"--sdl-text-subtle:{scheme.Text.Subtle};")
            .Append($"--sdl-text-body:{scheme.Text.Body};")
            .Append($"--sdl-text-on-accent:{scheme.Text.OnAccent};")
            .Append($"--sdl-text-label:{scheme.Text.Label};")
            .Append($"--sdl-primary:{scheme.Brand.Primary};")
            .Append($"--sdl-primary-hover:{scheme.Brand.PrimaryHover};")
            .Append($"--sdl-info:{scheme.Brand.Info};")
            .Append($"--sdl-success:{scheme.Brand.Success};")
            .Append($"--sdl-warning:{scheme.Brand.Warning};")
            .Append($"--sdl-danger:{scheme.Brand.Error};")
            .Append($"--sdl-focus-ring:{scheme.FocusRing};");

        AppendChip(css, "status-new", scheme.Chips.StatusNew);
        AppendChip(css, "status-triaged", scheme.Chips.StatusTriaged);
        AppendChip(css, "status-inprogress", scheme.Chips.StatusInProgress);
        AppendChip(css, "status-waiting", scheme.Chips.StatusWaiting);
        AppendChip(css, "status-resolved", scheme.Chips.StatusResolved);
        AppendChip(css, "status-closed", scheme.Chips.StatusClosed);
        AppendChip(css, "priority-low", scheme.Chips.PriorityLow);
        AppendChip(css, "priority-medium", scheme.Chips.PriorityMedium);
        AppendChip(css, "priority-high", scheme.Chips.PriorityHigh);
        AppendChip(css, "priority-critical", scheme.Chips.PriorityCritical);
        AppendChip(css, "category", scheme.Chips.Category);
        AppendChip(css, "neutral", scheme.Chips.Neutral);
        AppendChip(css, "detail", scheme.Chips.Detail);

        AppendAccent(css, "neutral", scheme.Accents.Neutral);
        AppendAccent(css, "info", scheme.Accents.Info);
        AppendAccent(css, "highlight", scheme.Accents.Highlight);
        AppendAccent(css, "caution", scheme.Accents.Caution);
        AppendAccent(css, "critical", scheme.Accents.Critical);
        AppendAccent(css, "positive", scheme.Accents.Positive);
    }

    private static void AppendChip(StringBuilder css, string name, ChipColors colors) =>
        css.Append($"--sdl-{name}-fg:{colors.Foreground};")
            .Append($"--sdl-{name}-bg:{colors.Background};")
            .Append($"--sdl-{name}-border:{colors.Border};");

    private static void AppendAccent(StringBuilder css, string name, AccentColors colors) =>
        css.Append($"--sdl-accent-{name}-fg:{colors.Foreground};")
            .Append($"--sdl-accent-{name}-bg:{colors.Surface};");
}
