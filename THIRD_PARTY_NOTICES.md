# Third-party notices

MSUI: Summoner's Legends is licensed under GNU GPL version 2. See `LICENSE`. The works
listed here retain their own copyright and license terms. No World of Warcraft
client files or other Blizzard game data are included in this repository or
covered by its license.

## Source incorporated or adapted

### SuperUI-ARPG (Azeroth Quest)

Copyright (C) 2026 SuperUI-ARPG contributors. GNU GPL version 2.
The runtime adapts the effect nodes, builders, palette and shaders under
`godot/scripts/Vfx` and `godot/shaders/vfx`. The local model cache in
`Valley.cs` follows the project's GLB prototype approach. The private data
preparation tool reads local manifests and keeps their objects outside the game packages.

The standalone extractor includes the managed format readers and pack compiler
from [SuperUI-ARPG](https://github.com/Yafrovon/SuperUI-ARPG/tree/62913628fd7d08ca18af6470d75dc4d9a40f1868/src)
at revision `62913628fd7d08ca18af6470d75dc4d9a40f1868`. The map stitcher is
adapted from that revision's `tools/MenuAssets/MapArtwork.cs`. War selects
its own subset of map tiles, spell icon paths and equipment IDs. The hand
equipment bindings and encounter coordinates are scalar selectors prepared
from the developer's local vMaNGOS data. The database stays local.

### MSUIClient

- Upstream project: `MSUIClient`
- Copyright: Copyright (C) 2026 MSUIClient contributors
- License: GNU GPL version 2 or, at your option, any later version
- Use: portions of the vanilla format, BLP recolor, managed MPQ, M2 animation,
  and character-export work in `src/WowFormats` were curated or adapted from
  this sibling project.
- The Signature Workshop in `Creator/Sketch/StudioSketch.Signatures.cs` also
  informed the Worldsplitter and Midnight Fan interpretations in
  `godot/scripts/SignatureEffects.cs`.

### MangosSuperUI

- Upstream project: `MangosSuperUI`
- Copyright: MangosSuperUI contributors
- License: GNU GPL version 2
- Use: portions of the format readers and the SharpGLTF-based skinned GLB
  writer in `src/WowFormats` were curated or adapted from this sibling project.

The complete GPL version 2 terms are in `LICENSE`.

### StormLib managed ports

- Upstream: <https://github.com/ladislav-zezula/StormLib>
- Copyright: Copyright (c) 1999-2013 Ladislav Zezula
- License: MIT
- Use: identified portions of `MpqArchive`, `MpqCrypto`, and
  `PkwareExplode` are managed ports or adaptations of StormLib's MPQ read path,
  cryptography, and `pklib/explode.c` implementation. The latter implements the
  PKWARE implode/explode format used by MPQ sectors; no proprietary PKWARE
  library is bundled.

## Packaged libraries

### SharpGLTF 1.0.6

- Upstream: <https://github.com/vpenades/SharpGLTF>
- Copyright: Copyright (c) 2025 Vicente Penades
- License: MIT
- Packages: `SharpGLTF.Core`, `SharpGLTF.Runtime`, and `SharpGLTF.Toolkit`
- Use: writing glTF 2.0 / GLB models.

### SkiaSharp 3.119.2

- Upstream: <https://github.com/mono/SkiaSharp>
- Copyright: Copyright (c) 2015-2016 Xamarin, Inc.; Copyright (c) 2017-2018
  Microsoft Corporation
- License: MIT
- Packages: `SkiaSharp`, its platform-native assets, and
  `SkiaSharp.NativeAssets.Linux.NoDependencies`
- Use: PNG decoding and deterministic pack-time element recoloring.

Skia's native distribution incorporates additional third-party work. The
projects copy the resolved package's complete `THIRD-PARTY-NOTICES.txt` into
build and publish output as `THIRD-PARTY-NOTICES.SkiaSharp.txt` so binary
redistributions retain those terms.

### Godot Engine 4.6.3

- Upstream: <https://godotengine.org/>
- Copyright: Copyright (c) 2014-present Godot Engine contributors; Copyright
  (c) 2007-2014 Juan Linietsky, Ariel Manzur
- License: MIT
- Use: desktop runtime and Android application engine.

### .NET runtime

- Upstream: <https://github.com/dotnet/runtime>
- Copyright: Copyright (c) .NET Foundation and Contributors
- License: MIT
- Use: managed runtime used by the Godot C# application and build tools.

## MIT license text

The following terms apply independently to each MIT-licensed work above:

```text
Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The applicable copyright notice(s) above and this permission notice shall be
included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

World of Warcraft and Blizzard Entertainment are trademarks or registered
trademarks of Blizzard Entertainment, Inc. Blizzard Entertainment does not
sponsor or endorse this project.
