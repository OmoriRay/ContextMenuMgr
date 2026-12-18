using ContextMenuMgr.Contracts;
using ContextMenuMgr.TrayHost;
using Xunit;

namespace ContextMenuMgr.Tests;

public sealed class ApprovalDigestTests
{
    private static (string Title, string Message) Read(ApprovalDigest digest) =>
        digest.Format(key => key, (key, args) => $"{key}|{args[0]}");

    [Fact]
    public void RepeatedLocationsCountOnceAndEnabledEntriesPreventBlockedClaim()
    {
        var digest = new ApprovalDigest();
        var item = new ContextMenuEntry { DisplayName = "Editor", KeyName = "open", IsPendingApproval = true };
        var alert = new BackendNotification { Kind = PipeNotificationKind.ItemDetected, Item = item };
        digest.Add(alert);
        digest.Add(alert with { Item = item with { Id = "folder", RegistryPath = "Directory" } });
        Assert.Equal("Tray.BlockedTitle|1", Read(digest).Title);
        digest.Add(alert with { Item = item with { KeyName = "edit", IsEnabled = true } });
        digest.Add(alert with { Item = item with { KeyName = "edit", Id = "another-location" } });
        Assert.Equal("Tray.PendingApprovalTitle", Read(digest).Title);
        digest.Clear();
        Assert.True(digest.IsEmpty);
        digest.Add(alert);
        Assert.Equal("Tray.BlockedTitle|1", Read(digest).Title);
    }

    [Fact]
    public void OpenWithUsesLatestSnapshotAndMixedAlertsCoverBothQueues()
    {
        var digest = new ApprovalDigest();
        var alert = new BackendNotification { Kind = PipeNotificationKind.OpenWithChanged, OpenWithPendingCount = 3 };
        digest.Add(alert);
        digest.Add(alert with { OpenWithPendingCount = 2 });
        Assert.Equal("Tray.OpenWithMessage|2", Read(digest).Message);
        digest.Add(new BackendNotification { Kind = PipeNotificationKind.ItemDetected,
            Item = new ContextMenuEntry { DisplayName = "Editor", IsPendingApproval = true } });
        Assert.Equal("Tray.MixedMessage|2", Read(digest).Message);
    }
}
