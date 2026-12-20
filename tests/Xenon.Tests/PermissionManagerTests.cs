using Xenon.Runtime.Permissions;
using Xunit;

namespace Xenon.Tests;

public sealed class PermissionManagerTests
{
    [Fact]
    public void AdminGroup_Triggers_OnAdminStatusChanged()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"xenon_perm_test_{Guid.NewGuid():N}");
        try
        {
            var perms = new PermissionManager(tempDir);
            var adminUpdates = new List<(string UserId, bool IsAdmin)>();
            perms.OnAdminStatusChanged = (id, isAdmin) => adminUpdates.Add((id, isAdmin));

            perms.AddUserToGroup("76561198000000001", "admin");
            Assert.True(perms.IsUserAdmin("76561198000000001"));
            Assert.Contains(("76561198000000001", true), adminUpdates);

            perms.RemoveUserFromGroup("76561198000000001", "admin");
            Assert.False(perms.IsUserAdmin("76561198000000001"));
            Assert.Contains(("76561198000000001", false), adminUpdates);
        }
        finally
        {
            Xenon.Runtime.Storage.BackgroundFileWriter.Flush();
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }
}
