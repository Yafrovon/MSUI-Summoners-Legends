# External asset-pack contract

The Godot project deliberately contains no converted game assets. Give the Asset Lab a PackBuilder output directory with `--pack <directory>`, set `SCROLLS_SLOTS_PACK`, or place it at `user://vanilla-spike-pack` (the optional Android path).

The runtime reads PackBuilder's exact camelCase `manifest.json` contract. It validates schema and the vanilla `1.12.1` source, recomputes the canonical `contentId`, verifies every asset's safe relative `objectPath`, byte `size`, and SHA-256, rejects reparse-point paths and GLBs with external URIs, and checks dependency IDs before importing anything.

By default the first asset with `kind: "model"` and `mediaType: "model/gltf-binary"` is displayed. Pass `--asset-id <id>` to select a particular model. Optional model metadata keys are `scale` (number), `defaultAnimation` (string), and `visibleGeosets` (integer array). Pass `--animation <name>` to override the default; locomotion/airborne loops repeat while JumpStart and JumpEnd remain one-shots. `--element <name>` selects the matching `image/png` dependency and applies it to every imported material in its declared `targetMaterial` family. Global-sequence tracks run concurrently with the selected character clip.

```json
{
  "schemaVersion": 1,
  "packVersion": "0.1.0",
  "generator": "scrolls-and-slots-packbuilder/0.1",
  "source": {
    "client": "wow",
    "era": "vanilla",
    "build": "1.12.1"
  },
  "contentId": "sha256:<canonical manifest payload hash>",
  "assets": [
    {
      "id": "character-proof",
      "kind": "model",
      "mediaType": "model/gltf-binary",
      "objectPath": "objects/sha256/<first-two-hash-characters>/<sha256>.glb",
      "sha256": "<64 hexadecimal characters>",
      "size": 1234,
      "dependsOn": [],
      "metadata": { "scale": 1.0, "defaultAnimation": "Stand" }
    }
  ]
}
```

Use `tools/validate-pack.ps1` before launching. On Android, copy the same directory to the Godot `user://vanilla-spike-pack` directory; no content is baked into the APK.
