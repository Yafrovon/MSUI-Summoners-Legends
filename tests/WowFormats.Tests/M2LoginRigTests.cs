using System.Buffers.Binary;
using System.Numerics;
using System.Text.Json.Nodes;
using Xunit;

namespace ScrollsAndSlots.WowFormats.Tests;

public sealed class M2LoginRigTests
{
    [Fact]
    public void DirectionalLightUsesBoneAxisWhilePointLightUsesPosition()
    {
        byte[] data = new byte[4096];
        void UInt(int o, uint v) => BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(o), v);
        void Float(int o, float v) => UInt(o, BitConverter.SingleToUInt32Bits(v));
        void Track(int o, int key, params float[] values) { UInt(o + 20, 1); UInt(o + 24, (uint)key); for (int i = 0; i < values.Length; i++) Float(key + i * 4, values[i]); }
        UInt(0x11c, 2); UInt(0x120, 512); UInt(0x34, 1); UInt(0x38, 1024);
        // A 90-degree rotation around raw +Y turns the light's +Z into +X.
        Track(1024 + 40, 1500, 0, MathF.Sqrt(.5f), 0, MathF.Sqrt(.5f));
        data[1024 + 8] = data[1024 + 9] = 255;
        Float(512 + 4, -99); Float(512 + 8, -99); Float(512 + 12, -99);
        Track(512 + 100, 1520, 2); Track(512 + 72, 1530, .5f, .25f, .1f);
        Track(512 + 44, 1550, .1f); Track(512 + 16, 1560, 1, .5f, .1f);
        int point = 512 + 212; data[point] = 1;
        Float(point + 4, 3); Float(point + 8, 4); Float(point + 12, 5); Track(point + 100, 1580, 1);
        var model = new M2Model { SourceBytes = data, Bones = [new M2Bone()] };
        JsonObject rig = M2LoginRig.Read(model);
        JsonArray direction = rig["lights"]![0]!["position"]!.AsArray();
        Assert.InRange(direction[0]!.GetValue<float>(), .999f, 1.001f);
        Assert.InRange(Math.Abs(direction[1]!.GetValue<float>()), 0, .001f);
        Assert.Equal(new float[] { 3, 5, -4 }, rig["lights"]![1]!["position"]!.AsArray().Select(x => x!.GetValue<float>()));
        Assert.Equal(new float[] { .1f, .05f, .03f }, rig["ambient"]!.AsArray().Select(x => x!.GetValue<float>()));
    }

    [Fact]
    public void RejectsOutOfBoundsLightTables()
    {
        byte[] data = new byte[1024];
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(0x11c), 4);
        BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(0x120), 1000);
        Assert.Throws<InvalidDataException>(() => M2LoginRig.Read(new M2Model { SourceBytes = data }));
    }

    [Fact]
    public void InstalledLoginRetainsAuthoredRigAndAnimationWhenConfigured()
    {
        string? path = Environment.GetEnvironmentVariable("WOW_VANILLA_DATA");
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path)) return;
        using var mount = new MpqMount(path);
        var model = Assert.IsType<M2Model>(M2Reader.Parse(mount.ReadFile(@"Interface\Glues\Models\UI_MainMenu\UI_MainMenu.m2")!));
        JsonObject rig = M2LoginRig.Read(model);
        Assert.Equal(3, rig["lights"]!.AsArray().Count);
        Assert.Equal(28, model.ParticleEmitters.Count);
        Assert.Equal(57, rig["bones"]!.AsArray().Count);
        Assert.Equal(22, rig["materials"]!.AsObject().Count);
        Assert.Contains(rig["materials"]!.AsObject(), x => x.Value?["translate"]?["times"]?.AsArray().Count > 1);
        Assert.Contains(rig["materials"]!.AsObject(), x => x.Value?["rgb"]?["times"]?.AsArray().Count > 1);
    }
}
