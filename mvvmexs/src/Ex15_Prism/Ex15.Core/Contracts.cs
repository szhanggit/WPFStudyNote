using Prism.Events;

namespace Ex15.Core;

/// <summary>Region names are plain strings; keep them in one place so shell and modules agree.</summary>
public static class RegionNames
{
    public const string Content = "ContentRegion";
}

/// <summary>Names under which dialogs are registered (RegisterDialog) and requested (ShowDialog).</summary>
public static class DialogNames
{
    public const string Confirm = "ConfirmDialog";
}

/// <summary>
/// An EventAggregator event: any ViewModel can publish a status text, the shell shows it.
/// Publisher and subscriber only share this type (same idea as the messenger in Ex09).
/// </summary>
public class StatusMessageEvent : PubSubEvent<string>
{
}
