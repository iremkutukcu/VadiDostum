namespace VadiDostum.Tests;

/// <summary>Finds the picture files of the app, so the tests can check that none is missing.</summary>
public static class Pictures
{
    private static readonly string Folder = FindFolder();

    public static string PathOf(string picture) => Path.Combine(Folder, picture);

    private static string FindFolder()
    {
        // Walk up from bin/ to the folder of the solution.
        var folder = new DirectoryInfo(AppContext.BaseDirectory);
        while (!Directory.Exists(Path.Combine(folder.FullName, "VadiDostum", "Resources"))) folder = folder.Parent!;
        return Path.Combine(folder.FullName, "VadiDostum", "Resources", "Images");
    }
}
