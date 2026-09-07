using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private ProfileInspection? _profileRecovery;
    private void BuildProfileRecovery()
    {
        _autoEncounter = false; _view = GameView.Start; ClearOverlay(); _world?.HideWorld();
        AddPanel(new Rect2(115, 120, 1050, 520), new Color("#171c25fa"), Gold, 2, 12);
        AddLabel("PROFILE RECOVERY", new Rect2(145, 145, 980, 50), 30, Gold);
        AddLabel("Your profile could not be loaded. The original file has not been changed.\n" + _profileRecovery!.PrimaryError,
            new Rect2(145, 215, 980, 100), 18, Parchment);
        PlayerProfile? backup = _profileRecovery.Backup;
        AddLabel(backup is null ? "No valid backup is available.\n" + _profileRecovery.BackupError :
            $"Verified backup: {backup.Summons.Count} summons • {backup.Inventory.Count} gear items • {backup.Gold:N0} gold\nRestoring keeps a separate copy of the rejected original.",
            new Rect2(145, 330, 980, 100), 18, Muted);
        AddButton("RESTORE VERIFIED BACKUP", new Rect2(145, 460, 980, 50), () => RecoverProfile(backup!), accent: true, disabled: backup is null);
        AddButton("START FRESH — PRESERVE OLD FILE", new Rect2(145, 530, 980, 45), () =>
            RecoverProfile(ProfileActions.NewGame(_content, Guid.NewGuid().ToString("N"), BitConverter.ToUInt64(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8)))));
    }
    private void RecoverProfile(PlayerProfile replacement)
    {
        try
        {
            string preserved = ProfileRecovery.PreserveAndWrite(_profilePath, replacement, _content);
            _profile = replacement; _profileRecovery = null; SyncInventory();
            _profileMessage = "Profile ready. Previous file preserved at " + Path.GetFileName(preserved);
            ShowView(GameView.Start);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
        { _profileRecovery = _profileRecovery! with { PrimaryError = error.Message }; BuildProfileRecovery(); }
    }
}
