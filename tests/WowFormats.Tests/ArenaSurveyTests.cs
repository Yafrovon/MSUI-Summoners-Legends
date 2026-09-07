using System.Numerics;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class ArenaSurveyTests
{
    [Fact]
    public void FlatOpenGroundOutscoresSlopesAndClutter()
    {
        // A 4x4 block of chunks: the west half is flat, the east half climbs
        // steeply; a building sits in the north-west corner.
        var chunks = new List<(McnkChunk, int, int)>();
        for (int gz = 0; gz < 4; gz++)
        for (int gx = 0; gx < 4; gx++)
        {
            var chunk = new McnkChunk { IndexX = gx, IndexY = gz, BaseZ = 50f, Heights = new float[AdtReader.VertexCountPerChunk] };
            if (gx >= 2)
            {
                for (int row = 0; row < 9; row++)
                for (int col = 0; col < 9; col++)
                    chunk.Heights[row * 17 + col] = (gx - 2) * 30f + col * 3.5f;
            }
            chunks.Add((chunk, gx, gz));
        }

        var field = new TerrainHeightField(chunks);
        Assert.Equal(50f, field.Sample(20f, 20f));
        Assert.True(field.Sample(100f, 20f) > 50f);
        Assert.Null(field.Sample(-5f, 20f));

        var doodads = new List<DoodadPlacement>();
        var wmos = new List<WmoPlacement>
        {
            new() { BbMinX = 0f, BbMinZ = 0f, BbMaxX = 60f, BbMaxZ = 60f, PosX = 30f, PosZ = 30f },
        };
        var bounds = new PlacementRect(0f, 0f, 4 * WorldPlacement.ChunkSize, 4 * WorldPlacement.ChunkSize);

        IReadOnlyList<ArenaCandidate> arenas = TerrainRegionBuilder.SurveyArenas(bounds, field, doodads, wmos);

        Assert.NotEmpty(arenas);
        ArenaCandidate best = arenas[0];
        Assert.True(best.Position.X < 2 * WorldPlacement.ChunkSize, "the flat west half should win");
        Assert.True(best.NearestObstacle >= 3.5f);
        Assert.Equal(0f, best.HeightRange, 3);
        Assert.All(arenas, arena => Assert.True(arena.Position.X + 3f < 0f || arena.Position.Z + 3f < 0f ||
                                                arena.Position.X > 60f + 3f || arena.Position.Z > 60f + 3f ||
                                                arena.NearestObstacle >= 3.5f));

        for (int i = 0; i < arenas.Count; i++)
        for (int j = i + 1; j < arenas.Count; j++)
        {
            float distance = Vector2.Distance(
                new Vector2(arenas[i].Position.X, arenas[i].Position.Z),
                new Vector2(arenas[j].Position.X, arenas[j].Position.Z));
            Assert.True(distance >= TerrainRegionBuilder.ArenaSpacing - 0.01f, "arenas must stay spread out");
        }
    }
}
