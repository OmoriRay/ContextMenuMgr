using ContextMenuMgr.Contracts;

namespace ContextMenuMgr.TrayHost;

/// <summary>One session's already scoped review alerts, separate from the authoritative queue.</summary>
internal sealed class ApprovalDigest
{
    private readonly Dictionary<string, ContextMenuEntry> _menus = new(StringComparer.OrdinalIgnoreCase);
    private int _openWith;
    private bool _allBlocked = true;

    public bool IsEmpty => _menus.Count == 0 && _openWith == 0;

    public void Add(BackendNotification notification)
    {
        // The service sends a snapshot count, not a delta.
        if (notification.Kind == PipeNotificationKind.OpenWithChanged)
            _openWith = notification.OpenWithPendingCount!.Value;
        else if (notification.Item is { } item)
        {
            _allBlocked &= !item.IsEnabled && item.IsPresentInRegistry && !item.IsDeleted;
            _menus[ContextMenuApprovalIdentity.CreateLogicalItemKey(item)] = item;
        }
    }

    public (string Title, string Message) Format(Func<string, string> translate, Func<string, object[], string> format)
    {
        if (_menus.Count == 0)
            return (translate("Tray.OpenWithTitle"), format("Tray.OpenWithMessage", [_openWith]));

        var title = _allBlocked
            ? format("Tray.BlockedTitle", [_menus.Count])
            : translate("Tray.PendingApprovalTitle");
        if (_openWith > 0)
            return (title, format("Tray.MixedMessage", [_openWith]));

        var names = _menus.Values.Select(item => item.DisplayName.Trim())
            .Where(name => name.Length > 0 && name.Length <= 48 && !name.Any(char.IsControl))
            .Distinct(StringComparer.OrdinalIgnoreCase).Take(2);
        var sample = string.Join(" · ", names);
        return (title, sample.Length == 0
            ? translate("Tray.ReviewHint")
            : format(_allBlocked ? "Tray.BlockedMessage" : "Tray.PendingApprovalMessage", [sample]));
    }

    public void Clear()
    {
        _menus.Clear();
        _openWith = 0;
        _allBlocked = true;
    }
}
