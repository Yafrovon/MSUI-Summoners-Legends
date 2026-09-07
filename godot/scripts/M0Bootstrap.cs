using Godot;

namespace ScrollsAndSlots.M0;

public partial class M0Bootstrap : Node3D
{
    private Label _status = null!;
    private Node3D _characterAnchor = null!;
    private Camera3D _camera = null!;
    private bool _smokeTest;
    private string? _capturePath;

    public override void _Ready()
    {
        _status = GetNode<Label>("Interface/SafeArea/Panel/Content/Status");
        _characterAnchor = GetNode<Node3D>("CharacterAnchor");
        _characterAnchor.Position = new Vector3(0.7f, 0, 0);
        _characterAnchor.RotationDegrees = new Vector3(0, -90, 0);
        _camera = GetNode<Camera3D>("Camera");
        _camera.LookAt(new Vector3(0, 1.05f, 0), Vector3.Up);

        var arguments = OS.GetCmdlineUserArgs();
        _smokeTest = arguments.Contains("--smoke-test");
        _capturePath = ReadArgument(arguments, "--capture");
        if (_capturePath is not null && !System.IO.Path.IsPathFullyQualified(_capturePath))
        {
            Fail("CAPTURE REJECTED\n--capture requires an absolute PNG path.");
            return;
        }
        var packPath = ResolvePackPath(arguments);
        LoadPack(
            packPath,
            ReadArgument(arguments, "--asset-id"),
            ReadArgument(arguments, "--element"),
            ReadArgument(arguments, "--animation"));
    }

    private void LoadPack(
        string packPath,
        string? assetId,
        string? element,
        string? animationOverride)
    {
        var result = PackValidator.Validate(packPath, assetId);
        if (!result.IsValid)
        {
            Fail($"PACK REJECTED\n{packPath}\n• {string.Join("\n• ", result.Errors)}");
            return;
        }

        var document = new GltfDocument();
        var state = new GltfState();
        var importError = document.AppendFromFile(result.SelectedAssetPath!, state, 0, result.PackRoot);
        if (importError != Error.Ok)
        {
            Fail($"GLB IMPORT FAILED ({importError})\n{result.SelectedAssetPath}");
            return;
        }

        var generatedScene = document.GenerateScene(state);
        if (generatedScene is null)
        {
            Fail("GLB IMPORT FAILED\nGodot did not generate a scene.");
            return;
        }

        _characterAnchor.AddChild(generatedScene);
        var scale = ReadMetadataFloat(result.SelectedAsset!.Metadata, "scale", 1.0f);
        _characterAnchor.Scale = Vector3.One * scale;
        if (!TryApplyVisibleGeosets(generatedScene, result.SelectedAsset.Metadata, out var geosetError))
        {
            Fail($"GEOSET SELECTION FAILED\n{geosetError}");
            return;
        }

        var recolored = ApplyElementTexture(generatedScene, result, element);
        if (!string.IsNullOrWhiteSpace(element) && !recolored)
        {
            Fail($"ELEMENT SELECTION FAILED\nNo '{element}' texture declared by the selected model matched an imported material.");
            return;
        }

        var requestedAnimation = string.IsNullOrWhiteSpace(animationOverride)
            ? ReadMetadataString(result.SelectedAsset.Metadata, "defaultAnimation")
            : animationOverride;
        var animation = PlayAnimation(generatedScene, requestedAnimation, _capturePath is not null);
        if (!string.IsNullOrWhiteSpace(requestedAnimation) && animation is null)
        {
            Fail($"ANIMATION SELECTION FAILED\nClip '{requestedAnimation}' was not found in the selected model.");
            return;
        }

        var animationLine = animation is null ? "no animation selected" : $"playing {animation}";
        _status.Text = $"PACK VERIFIED  •  {result.Manifest!.PackVersion}  •  {result.SelectedAsset.Id}\n" +
                       $"{result.Manifest.Source.Era} {result.Manifest.Source.Build}  •  {result.Manifest.Assets.Count} hashed asset(s)  •  {animationLine}\n" +
                       result.PackRoot + (recolored ? $"\n{element} recolor applied" : string.Empty);
        _status.Modulate = new Color(0.72f, 1.0f, 0.78f);

        if (_capturePath is not null)
        {
            CaptureAfterSettled(_capturePath);
        }
        else if (_smokeTest)
        {
            CallDeferred(nameof(QuitSmokeTest), 0);
        }
    }

    private void Fail(string message)
    {
        GD.PushError(message.Replace('\n', ' '));
        _status.Text = message;
        _status.Modulate = new Color(1.0f, 0.58f, 0.52f);
        if (_smokeTest || _capturePath is not null)
        {
            CallDeferred(nameof(QuitSmokeTest), 1);
        }
    }

    private async void CaptureAfterSettled(string path)
    {
        for (var frame = 0; frame < 18; frame++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }

        try
        {
            var directory = System.IO.Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
            var error = GetViewport().GetTexture().GetImage().SavePng(path);
            if (error != Error.Ok)
            {
                GD.PushError($"Capture failed ({error}): {path}");
                GetTree().Quit(1);
                return;
            }
            GD.Print($"Capture saved: {path}");
            GetTree().Quit(0);
        }
        catch (Exception exception)
        {
            GD.PushError($"Capture failed: {exception.Message}");
            GetTree().Quit(1);
        }
    }

    private void QuitSmokeTest(int exitCode) => GetTree().Quit(exitCode);

    private static string ResolvePackPath(string[] arguments)
    {
        for (var index = 0; index < arguments.Length - 1; index++)
        {
            if (arguments[index] == "--pack")
            {
                return System.IO.Path.GetFullPath(arguments[index + 1]);
            }
        }

        var environmentPath = System.Environment.GetEnvironmentVariable("SCROLLS_SLOTS_PACK");
        return string.IsNullOrWhiteSpace(environmentPath)
            ? ProjectSettings.GlobalizePath("user://vanilla-spike-pack")
            : System.IO.Path.GetFullPath(environmentPath);
    }

    private static string? ReadArgument(string[] arguments, string name)
    {
        for (var index = 0; index < arguments.Length - 1; index++)
        {
            if (arguments[index] == name)
            {
                return arguments[index + 1];
            }
        }

        return null;
    }

    private static string? ReadMetadataString(System.Text.Json.Nodes.JsonObject? metadata, string name)
    {
        try { return metadata?[name]?.GetValue<string>(); }
        catch (InvalidOperationException) { return null; }
    }

    private static float ReadMetadataFloat(System.Text.Json.Nodes.JsonObject? metadata, string name, float fallback)
    {
        try
        {
            var result = metadata?[name]?.GetValue<float>() ?? fallback;
            return float.IsFinite(result) && result > 0 && result <= 100 ? result : fallback;
        }
        catch (InvalidOperationException)
        {
            return fallback;
        }
    }

    private static bool TryApplyVisibleGeosets(
        Node root,
        System.Text.Json.Nodes.JsonObject? metadata,
        out string? error)
    {
        error = null;
        if (metadata is null || !metadata.TryGetPropertyValue("visibleGeosets", out var geosetNode))
        {
            return true;
        }
        if (geosetNode is not System.Text.Json.Nodes.JsonArray array)
        {
            error = "Model metadata visibleGeosets must be an integer array.";
            return false;
        }

        var visible = new HashSet<int>();
        foreach (var value in array)
        {
            try
            {
                if (value is null || value.GetValue<int>() < 0)
                {
                    error = "Model metadata visibleGeosets contains a null or negative ID.";
                    return false;
                }
                visible.Add(value.GetValue<int>());
            }
            catch (InvalidOperationException)
            {
                error = "Model metadata visibleGeosets contains a non-integer value.";
                return false;
            }
        }

        if (visible.Count == 0)
        {
            error = "Model metadata contains visibleGeosets but no valid geoset IDs.";
            return false;
        }

        var matched = 0;
        var hidden = 0;
        var matchedIds = new HashSet<int>();
        foreach (var mesh in FindNodes<MeshInstance3D>(root))
        {
            if (!TryReadGeosetId(mesh, root, out var id)) continue;
            matched++;
            matchedIds.Add(id);
            mesh.Visible = visible.Contains(id);
            if (!mesh.Visible) hidden++;
        }

        var missing = visible.Except(matchedIds).Order().ToArray();
        if (matched == 0 || missing.Length > 0)
        {
            error = matched == 0
                ? "The imported model exposed no named geosets."
                : $"The imported model is missing selected geoset ID(s): {string.Join(", ", missing)}.";
            return false;
        }

        GD.Print($"Geoset visibility: matched {matched}, hid {hidden}, selected {visible.Count} id(s)");
        return true;
    }

    private static bool TryReadGeosetId(MeshInstance3D mesh, Node traversalRoot, out int id)
    {
        if (TryParseGeosetName(mesh.Name.ToString(), out id)) return true;
        if (mesh.Mesh is not null && TryParseGeosetName(mesh.Mesh.ResourceName, out id)) return true;

        Node? ancestor = mesh.GetParent();
        while (ancestor is not null)
        {
            if (TryParseGeosetName(ancestor.Name.ToString(), out id)) return true;
            if (ancestor == traversalRoot) break;
            ancestor = ancestor.GetParent();
        }

        id = 0;
        return false;
    }

    private static bool TryParseGeosetName(string name, out int id)
    {
        const string prefix = "Geoset_";
        id = 0;
        var start = name.IndexOf(prefix, StringComparison.Ordinal);
        if (start < 0) return false;
        start += prefix.Length;
        var end = name.IndexOf('_', start);
        var idText = end < 0 ? name[start..] : name[start..end];
        return int.TryParse(idText, out id);
    }

    private static bool ApplyElementTexture(Node root, PackValidationResult result, string? element)
    {
        if (string.IsNullOrWhiteSpace(element)) return false;
        var declaredDependencies = result.SelectedAsset!.DependsOn.ToHashSet(StringComparer.Ordinal);
        var textureAsset = result.Manifest!.Assets.FirstOrDefault(asset =>
            declaredDependencies.Contains(asset.Id) &&
            string.Equals(asset.MediaType, "image/png", StringComparison.Ordinal) &&
            string.Equals(ReadMetadataString(asset.Metadata, "element"), element, StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(ReadMetadataString(asset.Metadata, "targetMaterial")));
        if (textureAsset is null) return false;

        var texturePath = System.IO.Path.Combine(result.PackRoot,
            textureAsset.ObjectPath.Replace('/', System.IO.Path.DirectorySeparatorChar));
        var image = Image.LoadFromFile(texturePath);
        if (image is null || image.IsEmpty()) return false;
        var texture = ImageTexture.CreateFromImage(image);
        var targetMaterial = ReadMetadataString(textureAsset.Metadata, "targetMaterial");
        var applied = false;
        foreach (var meshInstance in FindNodes<MeshInstance3D>(root))
        {
            if (meshInstance.Mesh is null) continue;
            for (var surface = 0; surface < meshInstance.Mesh.GetSurfaceCount(); surface++)
            {
                var material = meshInstance.GetActiveMaterial(surface);
                if (material is not BaseMaterial3D baseMaterial ||
                    !MatchesMaterialFamily(material.ResourceName, targetMaterial)) continue;
                var copy = (BaseMaterial3D)baseMaterial.Duplicate();
                copy.AlbedoTexture = texture;
                meshInstance.SetSurfaceOverrideMaterial(surface, copy);
                applied = true;
            }
        }
        return applied;
    }

    private static bool MatchesMaterialFamily(string actualName, string? targetName)
    {
        if (string.IsNullOrWhiteSpace(targetName)) return false;
        return string.Equals(actualName, targetName, StringComparison.Ordinal) ||
               actualName.StartsWith(targetName + "__", StringComparison.Ordinal);
    }

    private static string? PlayAnimation(Node root, string? requested, bool freezeAtCaptureTime)
    {
        var players = FindAnimationPlayers(root).ToArray();
        AnimationPlayer? foregroundPlayer = null;
        StringName? foregroundName = null;

        if (!string.IsNullOrWhiteSpace(requested))
        {
            foreach (var player in players)
            {
                if (!player.HasAnimation(requested)) continue;
                foregroundPlayer = player;
                foregroundName = requested;
                break;
            }

            if (foregroundPlayer is null) return null;
        }
        else
        {
            foreach (var player in players)
            {
                foreach (var candidate in player.GetAnimationList())
                {
                    if (candidate == "RESET" || IsGlobalSequence(candidate)) continue;
                    foregroundPlayer = player;
                    foregroundName = candidate;
                    break;
                }
                if (foregroundPlayer is not null) break;
            }
        }

        if (foregroundPlayer is not null && foregroundName is not null)
            PlaySelectedAnimation(foregroundPlayer, foregroundName, freezeAtCaptureTime);

        int globalLoops = PlayGlobalSequences(
            players, foregroundPlayer, foregroundName, freezeAtCaptureTime);
        GD.Print($"Animation playback: foreground=" +
                 $"{(foregroundName is null ? "none" : foregroundName.ToString())}, " +
                 $"globalLoops={globalLoops}");

        return foregroundName?.ToString();
    }

    /// <summary>
    /// Godot's AnimationPlayer has one active foreground clip. M2 global
    /// sequences are independent clocks (blinking is the canonical example),
    /// so each global clip receives a duplicated player rooted beside the
    /// imported player. The duplicate targets the same skeleton and is added
    /// after the foreground player, giving deterministic update order.
    /// </summary>
    private static int PlayGlobalSequences(
        IReadOnlyList<AnimationPlayer> sourcePlayers,
        AnimationPlayer? foregroundPlayer,
        StringName? foregroundName,
        bool freezeAtCaptureTime)
    {
        int started = 0;
        foreach (var source in sourcePlayers)
        {
            foreach (var candidate in source.GetAnimationList())
            {
                if (!IsGlobalSequence(candidate)) continue;
                if (ReferenceEquals(source, foregroundPlayer) &&
                    foregroundName is not null && candidate == foregroundName)
                    continue;

                var parent = source.GetParent();
                if (parent is null || source.Duplicate() is not AnimationPlayer loopPlayer)
                {
                    GD.PushWarning($"Could not start global animation '{candidate}'.");
                    continue;
                }

                loopPlayer.Name = $"{source.Name}_GlobalLoop_{started:D2}";
                parent.AddChild(loopPlayer);
                loopPlayer.Stop();
                PlaySelectedAnimation(loopPlayer, candidate, freezeAtCaptureTime);
                started++;
            }
        }

        return started;
    }

    private static bool IsGlobalSequence(StringName name) =>
        name.ToString().StartsWith("GlobalSequence_", StringComparison.Ordinal);

    private static void PlaySelectedAnimation(AnimationPlayer player, StringName name, bool freezeAtCaptureTime)
    {
        var animation = player.GetAnimation(name);
        ConfigureLoopMode(animation, name.ToString());
        player.Play(name);
        if (!freezeAtCaptureTime) return;

        var fixedTime = animation.Length <= 0
            ? 0
            : Math.Min(0.25, animation.Length * 0.5);
        player.Seek(fixedTime, true);
        player.Pause();
    }

    private static void ConfigureLoopMode(Animation animation, string name)
    {
        animation.LoopMode = name is
            "Stand" or "Walk" or "Run" or "Walkbackwards" or "Jump" or "Fall" ||
            name.StartsWith("GlobalSequence_", StringComparison.Ordinal)
                ? Animation.LoopModeEnum.Linear
                : Animation.LoopModeEnum.None;
    }

    private static IEnumerable<AnimationPlayer> FindAnimationPlayers(Node root)
    {
        if (root is AnimationPlayer player)
        {
            yield return player;
        }

        foreach (Node child in root.GetChildren())
        {
            foreach (var descendant in FindAnimationPlayers(child))
            {
                yield return descendant;
            }
        }
    }

    private static IEnumerable<T> FindNodes<T>(Node root) where T : Node
    {
        if (root is T match) yield return match;
        foreach (Node child in root.GetChildren())
            foreach (var descendant in FindNodes<T>(child))
                yield return descendant;
    }
}
