namespace GameLibrary.App.Data;

public static class AppPaths
{
    /// <summary>
    /// Returns the "data" folder next to the solution file, or next to the
    /// executable if no solution file is found.
    /// </summary>
    public static string DataFolder()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null && directory.GetFiles("*.sln").Length == 0)
            directory = directory.Parent;

        string path = Path.Combine(directory?.FullName ?? AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(path);
        return path;
    }
}
