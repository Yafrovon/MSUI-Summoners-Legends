using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0;

public partial class GameApp
{
    private PlayerProfile _profile = null!;
    private string _profilePath = "";
    private string? _profileMessage;
    private OwnedSummon SelectedOwned => _profile.Summons[Math.Clamp(_selectedSummon, 0, _profile.Summons.Count - 1)];

    private void LoadProfile(string[] arguments)
    {
        _profilePath = ReadArgument(arguments, "--profile") ?? ProjectSettings.GlobalizePath("user://profiles/main.json");
        if (!Path.IsPathFullyQualified(_profilePath)) throw new InvalidDataException("--profile needs an absolute file path.");
        if (File.Exists(_profilePath) || File.Exists(_profilePath + ".bak"))
        {
            ProfileInspection inspected = ProfileRecovery.Inspect(_profilePath, _content);
            if (inspected.Primary is not null) _profile = inspected.Primary;
            else
            {
                _profileRecovery = inspected;
                _profile = inspected.Backup ?? ProfileActions.NewGame(_content, "recovery-preview", 1);
            }
        }
        else
        {
            _profile = ProfileActions.NewGame(_content, Guid.NewGuid().ToString("N"),
                BitConverter.ToUInt64(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8)));
            ProfileSaveService.SaveFile(_profilePath, _profile, _content, _content.AlphaRules.Limits);
        }
        SyncInventory();
    }

    private void SyncInventory()
    {
        _inventory.Clear();
        _inventory.AddRange(_profile.Inventory);
        _selectedSummon = Math.Clamp(_selectedSummon, 0, Math.Max(0, _profile.Summons.Count - 1));
        _selectedItem = Math.Clamp(_selectedItem, 0, Math.Max(0, _inventory.Count - 1));
    }

    private void CommitProfile(PlayerProfile candidate)
    {
        ProfileSaveService.SaveFile(_profilePath, candidate, _content, _content.AlphaRules.Limits);
        string? previousOutcome = _profile.LastEncounter?.EncounterId;
        _profile = candidate;
        SyncInventory();
        if (candidate.LastEncounter is { } outcome && previousOutcome != outcome.EncounterId)
            try { BattleDiagnostics.Write(Path.Combine(Path.GetDirectoryName(_profilePath)!, "diagnostics"), outcome, _content); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { GD.PrintErr("Diagnostic export failed: " + error.Message); }
    }

    private void ProfileAction(Func<PlayerProfile> action, string message)
    {
        try { CommitProfile(action()); _profileMessage = message; }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidOperationException or OverflowException or UnauthorizedAccessException)
        { _profileMessage = error.Message; GD.PrintErr($"Profile action rejected: {error}"); }
        ShowView(_view);
    }

    private bool CanEnterSelected(ZoneDefinition zone) =>
        new CampaignProgress(_profile.ClearedStages).CanEnter(_content, zone.Id, _difficulty, _selectedStage) &&
        _profile.Team.Count > 0 && _inventory.Count < _content.AlphaRules.Limits.GearItems;

    private OwnedSummon[] RefugeRoster() => _profile.Summons.Where(x => x.Location == SummonLocation.Active)
        .OrderByDescending(x => x.Id == SelectedOwned.Id).ThenByDescending(x => _profile.Team.Contains(x.Id)).ThenBy(x => x.Id, StringComparer.Ordinal).Take(12).ToArray();

    private void SetWorldRoster(GameView view)
    {
        if (!WorldActive) return;
        if (_profile.Summons.Count == 0) { _world!.SetRoster([]); return; }
        IReadOnlyList<CombatUnitTemplate> units = view == GameView.Battle ? ProfileActions.Team(_profile, _content)
            : view == GameView.Gear ? [ProfileActions.Unit(_profile, _content, SelectedOwned.Id)]
            : RefugeRoster()
                .Select(x => ProfileActions.Unit(_profile, _content, x.Id)).ToArray();
        _world!.SetRoster(units);
    }
}
