namespace Ex02_PropertyNotification.Models;

/// <summary>
/// Step 0: no change notification at all.
/// The UI reads the value once and never hears about later changes.
/// </summary>
public class PlainPerson
{
    public string Name { get; set; } = "Plain Tom";
}
