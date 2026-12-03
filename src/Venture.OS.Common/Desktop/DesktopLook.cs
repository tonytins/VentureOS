using System.Globalization;
using Venture.OS.Interface;

namespace Venture.OS.Desktop;

/// <summary>Whether the desktop is light, dark, or dark on a schedule.</summary>
public enum LookMode
{
    /// <summary>Always light.</summary>
    Light,

    /// <summary>Always dark.</summary>
    Dark,

    /// <summary>Dark from <see cref="DesktopLook.DarkFrom"/> until <see cref="DesktopLook.DarkUntil"/>, light otherwise.</summary>
    Auto,
}

/// <summary>How the dock behaves.</summary>
public enum DockMode
{
    /// <summary>Always shown; zoomed and new windows stop above it.</summary>
    Always,

    /// <summary>Hidden until the pointer reaches the bottom of the screen, and hidden again a moment after it leaves.</summary>
    AutoHide,

    /// <summary>Shown unless a window would cover it, and shown when the pointer reaches the bottom of the screen.</summary>
    Dodge,
}

/// <summary>How lists and text areas show that they scroll.</summary>
public enum ScrollBarStyle
{
    /// <summary>Always shown when the content doesn't fit: a thumb in the accent on a track, with arrows at each end.</summary>
    Classic,

    /// <summary>A thin bar over the content, shown while it scrolls or the pointer is over it, and hidden otherwise.</summary>
    Automatic,
}

/// <summary>How the menu bar is drawn.</summary>
public enum MenuBarStyle
{
    /// <summary>Opaque: the palette's gradient under Tiger's gloss.</summary>
    Classic,

    /// <summary>Glass: the wallpaper, blurred, under a tint and Tiger's gloss.</summary>
    Translucent,
}

/// <summary>
/// The desktop's look as the user chose it: light, dark, or on a schedule; the accent; rounded or square window
/// corners; the wallpaper, by name, or the sky; the dock; scroll bars; the menu bar; and whether glass is turned off.
/// </summary>
/// <param name="Mode">Light, dark, or on a schedule.</param>
/// <param name="Accent">The accent as chosen.</param>
/// <param name="RoundedCorners">Whether windows have rounded corners.</param>
/// <param name="Wallpaper">The wallpaper's name, its picture's without <c>.png</c>, such as <c>Earthset</c>, or <see cref="Sky"/>.</param>
/// <param name="DarkFrom">When a scheduled look turns dark, as a time of day.</param>
/// <param name="DarkUntil">When it turns light again; before <paramref name="DarkFrom"/>, the dark runs overnight.</param>
/// <param name="Dock">How the dock behaves.</param>
/// <param name="ScrollBars">How lists and text areas show that they scroll.</param>
/// <param name="MenuBar">How the menu bar is drawn.</param>
/// <param name="ReduceTransparency">
/// Whether every glass, the dock's, toasts', and a translucent menu bar's, is drawn opaque. It outranks
/// <paramref name="MenuBar"/>, which is kept for when it's turned off.
/// </param>
public sealed record DesktopLook(
    LookMode Mode, UIColor Accent, bool RoundedCorners, string Wallpaper, TimeSpan DarkFrom, TimeSpan DarkUntil,
    DockMode Dock = DockMode.Always, ScrollBarStyle ScrollBars = ScrollBarStyle.Classic,
    MenuBarStyle MenuBar = MenuBarStyle.Classic, bool ReduceTransparency = false)
{
    /// <summary>A menu bar style as written: <c>classic</c> or <c>translucent</c>.</summary>
    public static string FormatMenuBar(MenuBarStyle style) => style switch
    {
        MenuBarStyle.Translucent => "translucent",
        _ => "classic",
    };

    /// <summary>Reads a menu bar style as written, or gives <see langword="false"/>.</summary>
    public static bool TryParseMenuBar(string? text, out MenuBarStyle style)
    {
        (var known, style) = text switch
        {
            "classic" => (true, MenuBarStyle.Classic),
            "translucent" => (true, MenuBarStyle.Translucent),
            _ => (false, MenuBarStyle.Classic),
        };
        return known;
    }

    /// <summary>Transparency as scripts and the <c>appearance</c> command write it: <c>full</c> or <c>reduced</c>.</summary>
    public static string FormatTransparency(bool reduced) => reduced ? "reduced" : "full";

    /// <summary>Reads transparency as scripts write it, giving whether it's reduced, or gives <see langword="false"/>.</summary>
    public static bool TryParseTransparency(string? text, out bool reduced)
    {
        (var known, reduced) = text switch
        {
            "full" => (true, false),
            "reduced" => (true, true),
            _ => (false, false),
        };
        return known;
    }

    /// <summary>A scroll bar style as written: <c>classic</c> or <c>automatic</c>.</summary>
    public static string FormatScrollBars(ScrollBarStyle style) => style switch
    {
        ScrollBarStyle.Automatic => "automatic",
        _ => "classic",
    };

    /// <summary>Reads a scroll bar style as written, or gives <see langword="false"/>.</summary>
    public static bool TryParseScrollBars(string? text, out ScrollBarStyle style)
    {
        (var known, style) = text switch
        {
            "classic" => (true, ScrollBarStyle.Classic),
            "automatic" => (true, ScrollBarStyle.Automatic),
            _ => (false, ScrollBarStyle.Classic),
        };
        return known;
    }

    /// <summary>A dock mode as written: <c>always</c>, <c>autohide</c>, or <c>dodge</c>.</summary>
    public static string FormatDock(DockMode mode) => mode switch
    {
        DockMode.AutoHide => "autohide",
        DockMode.Dodge => "dodge",
        _ => "always",
    };

    /// <summary>Reads a dock mode as written, or gives <see langword="false"/>.</summary>
    public static bool TryParseDock(string? text, out DockMode mode)
    {
        (var known, mode) = text switch
        {
            "always" => (true, DockMode.Always),
            "autohide" => (true, DockMode.AutoHide),
            "dodge" => (true, DockMode.Dodge),
            _ => (false, DockMode.Always),
        };
        return known;
    }

    /// <summary>The wallpaper name for the sky, the gradient the palette draws, in place of a picture.</summary>
    public const string Sky = "sky";

    /// <summary>The look a desktop starts with: auto, GNOME blue, rounded corners, Charger, and dark 7 PM to 7 AM.</summary>
    public static DesktopLook Standard { get; } = new(
        LookMode.Auto, DesktopPalette.StandardAccent, RoundedCorners: true, "Charger",
        TimeSpan.FromHours(19), TimeSpan.FromHours(7));

    /// <summary>
    /// Whether it's dark at a time of day: always for <see cref="LookMode.Dark"/>, never for
    /// <see cref="LookMode.Light"/>, and on the schedule for <see cref="LookMode.Auto"/>, which is light when the
    /// time isn't known.
    /// </summary>
    public bool IsDarkAt(TimeSpan? timeOfDay) => Mode switch
    {
        LookMode.Dark => true,
        LookMode.Auto when timeOfDay is { } time => DarkFrom <= DarkUntil
            ? time >= DarkFrom && time < DarkUntil
            : time >= DarkFrom || time < DarkUntil,
        _ => false,
    };

    /// <summary>
    /// The palette for this look at a time of day; for the standard light look, the shared
    /// <see cref="DesktopPalette.Light"/>.
    /// </summary>
    public DesktopPalette PaletteAt(TimeSpan? timeOfDay)
    {
        var dark = IsDarkAt(timeOfDay);
        return !dark && Accent == DesktopPalette.StandardAccent ? DesktopPalette.Light : DesktopPalette.Create(Accent, dark);
    }

    /// <summary>A mode as the file and scripts write it: <c>light</c>, <c>dark</c>, or <c>auto</c>.</summary>
    public static string FormatMode(LookMode mode) => mode switch
    {
        LookMode.Dark => "dark",
        LookMode.Auto => "auto",
        _ => "light",
    };

    /// <summary>Reads a mode as the file and scripts write it.</summary>
    public static bool TryParseMode(string? text, out LookMode mode)
    {
        (var known, mode) = text switch
        {
            "light" => (true, LookMode.Light),
            "dark" => (true, LookMode.Dark),
            "auto" => (true, LookMode.Auto),
            _ => (false, LookMode.Light),
        };
        return known;
    }

    /// <summary>A time of day as the file and scripts write it, 24-hour: <c>19:00</c>.</summary>
    public static string FormatTime(TimeSpan time) =>
        string.Create(CultureInfo.InvariantCulture, $"{time.Hours:00}:{time.Minutes:00}");

    /// <summary>Reads a time of day written <c>HH:MM</c>, 24-hour, from <c>00:00</c> to <c>23:59</c>.</summary>
    public static bool TryParseTime(string? text, out TimeSpan time)
    {
        time = default;
        if (text is not { Length: 5 } || text[2] != ':'
            || !int.TryParse(text.AsSpan(0, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var hours)
            || !int.TryParse(text.AsSpan(3, 2), NumberStyles.None, CultureInfo.InvariantCulture, out var minutes)
            || hours > 23 || minutes > 59)
            return false;

        time = new TimeSpan(hours, minutes, 0);
        return true;
    }

    /// <summary>
    /// Whether a wallpaper name can name a picture: <see cref="Sky"/>, or a plain name without a slash or a dot at
    /// its start, which would leave the wallpapers folder.
    /// </summary>
    public static bool IsWallpaperName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Length <= 64 && !name.Contains('/') && !name.Contains('\\')
        && name[0] != '.' && name.Trim() == name;
}
