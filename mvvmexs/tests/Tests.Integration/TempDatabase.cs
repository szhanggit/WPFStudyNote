namespace Tests.Integration;

/// <summary>
/// A unique SQLite file path in the temp folder, deleted on Dispose.
/// Every test gets its own database, so tests never influence each other.
/// </summary>
public sealed class TempDatabase : IDisposable
{
    public TempDatabase()
    {
        var folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MvvmExamplesTests");
        Directory.CreateDirectory(folder);
        Path = System.IO.Path.Combine(folder, $"ex13-{Guid.NewGuid():N}.db");
    }

    public string Path { get; }

    public void Dispose()
    {
        // The app under test may need a moment to release the file after it was killed.
        for (var attempt = 0; attempt < 10; attempt++)
        {
            try
            {
                if (File.Exists(Path)) File.Delete(Path);
                return;
            }
            catch (IOException)
            {
                Thread.Sleep(200);
            }
        }
    }
}
