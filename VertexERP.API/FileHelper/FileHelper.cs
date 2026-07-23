public static class FileHelper
{
    /// <summary>
    /// Gets the source folder by traversing the directory hierarchy.
    /// </summary>
    /// <returns>The path of the source folder if found; otherwise, null.</returns>
    public static string GetSourceFolder()
    {
        string projectRoot = AppContext.BaseDirectory;
        DirectoryInfo directoryInfo = new DirectoryInfo(projectRoot);

        while (directoryInfo != null && !directoryInfo.Name.Equals("VertexERP.API", StringComparison.OrdinalIgnoreCase))
        {
            directoryInfo = directoryInfo.Parent;
        }

        return directoryInfo != null ? Path.Combine(directoryInfo.FullName, "Biometric") : null;
    }

    /// <summary>
    /// Copies files recursively from the source directory to the destination directory.
    /// </summary>
    /// <param name="sourceDir">The source directory.</param>
    /// <param name="destDir">The destination directory.</param>
    public static void CopyFilesRecursively(string sourceDir, string destDir)
    {
        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, true);
        }
    }
}
