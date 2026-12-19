namespace Ex08_ContentAndHeaderTemplates;

/// <summary>A data object shown through ContentTemplate.</summary>
public class StudentCard
{
    public string Name { get; set; } = "";
    public string ClassName { get; set; } = "";
    public int Score { get; set; }
    public bool IsMonitor { get; set; }
}

/// <summary>Header data for the TabControl's HeaderTemplate.</summary>
public class TabHeaderInfo
{
    public string Title { get; set; } = "";
    public string Icon { get; set; } = "";
    public int Badge { get; set; }
}
