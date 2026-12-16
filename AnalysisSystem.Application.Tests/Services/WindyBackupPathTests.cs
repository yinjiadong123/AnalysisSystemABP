using System;
using System.IO;
using AnalysisSystem.Application.Tools;
using Xunit;

namespace AnalysisSystem.Application.Tests.Services;

public class WindyBackupPathTests
{
    [Fact]
    public void CutFile_preserves_existing_backup_on_name_collision()
    {
        var root = Path.Combine(Path.GetTempPath(), "wind-backup-test-" + Guid.NewGuid());
        var destination = Path.Combine(root, "backup");
        Directory.CreateDirectory(destination);
        try
        {
            var source = Path.Combine(root, "input.bin");
            var existing = Path.Combine(destination, "input.bin");
            File.WriteAllText(source, "new");
            File.WriteAllText(existing, "original");
            Assert.Throws<IOException>(() => FileHelper.CutFile(source, destination));
            Assert.Equal("original", File.ReadAllText(existing));
            Assert.Equal("new", File.ReadAllText(source));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void CutFile_moves_inside_destination_directory_without_trailing_separator()
    {
        var root = Path.Combine(Path.GetTempPath(), "wind-backup-test-" + Guid.NewGuid());
        Directory.CreateDirectory(root);
        try
        {
            var source = Path.Combine(root, "input.bin");
            var destination = Path.Combine(root, "backup");
            File.WriteAllText(source, "test");
            Assert.True(FileHelper.CutFile(source, destination));
            Assert.True(File.Exists(Path.Combine(destination, "input.bin")));
            Assert.False(File.Exists(source));
        }
        finally { Directory.Delete(root, true); }
    }
}
