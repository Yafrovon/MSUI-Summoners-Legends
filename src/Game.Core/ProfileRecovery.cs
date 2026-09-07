namespace ScrollsAndSlots.Game.Core;

public sealed record ProfileInspection(PlayerProfile? Primary, PlayerProfile? Backup, string? PrimaryError, string? BackupError);

public static class ProfileRecovery
{
    /// <summary>Read-only inspection; recovery happens only through an explicit owner UI action.</summary>
    public static ProfileInspection Inspect(string path, GameContent content)
    {
        PlayerProfile? Read(string candidate, out string? error)
        {
            error = null;
            if (!File.Exists(candidate)) { error = "File is missing."; return null; }
            try { return ProfileSaveService.LoadFile(candidate, content, content.AlphaRules.Limits); }
            catch (Exception failure) when (failure is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or InvalidOperationException)
            { error = failure.Message; return null; }
        }
        PlayerProfile? primary = Read(path, out string? primaryError);
        if (primary is not null) return new(primary, null, null, null);
        PlayerProfile? backup = Read(path + ".bak", out string? backupError);
        return new(null, backup, primaryError, backupError);
    }

    /// <summary>Owner-operated recovery preserves the rejected original before the atomic replacement.</summary>
    public static string PreserveAndWrite(string path, PlayerProfile replacement, GameContent content)
    {
        _ = ProfileSaveService.Serialize(replacement, content, content.AlphaRules.Limits);
        string preserved = Path.GetFullPath(path) + ".damaged-" + DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff") + ".json";
        if (File.Exists(path)) File.Copy(path, preserved, overwrite: false);
        ProfileSaveService.SaveFile(path, replacement, content, content.AlphaRules.Limits);
        return preserved;
    }
}
