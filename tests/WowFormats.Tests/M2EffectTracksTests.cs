using Xunit;
using System.Text.Json.Nodes;
using ScrollsAndSlots.WowFormats;
namespace WowFormats.Tests;

public sealed class M2EffectTracksTests
{
    private static (byte[],M2Model) Source(int interpolation=1)
    {
        var d=new byte[512];void U(int o,uint v)=>BitConverter.GetBytes(v).CopyTo(d,o);
        BitConverter.GetBytes((ushort)interpolation).CopyTo(d,32);BitConverter.GetBytes((short)0).CopyTo(d,34);
        U(44,3);U(48,128);U(52,3);U(56,160);U(128,0);U(132,500);U(136,1000);
        return(d,new M2Model {SourceBytes=d,GlobalSequenceDurations=[1000]});
    }
    [Fact]
    public void EmissionTracksRetainEveryKeyAndTheirIndependentLoop()
    {
        var(d,m)=Source();foreach(var(i,v) in new[]{(0,0f),(1,80f),(2,0f)})BitConverter.GetBytes(v).CopyTo(d,160+i*4);
        var track=M2EffectTracks.Track(m,32)!;
        Assert.Equal(3,track["times"]!.AsArray().Count);Assert.True(track["loop"]!.GetValue<bool>());
        Assert.Equal(80,track["values"]![1]![0]!.GetValue<float>());Assert.Equal(1000u,track["duration"]!.GetValue<uint>());
    }
    [Fact]
    public void CubicTracksPreserveIncomingAndOutgoingTangents()
    {
        var(d,m)=Source(2);for(int i=0;i<9;i++)BitConverter.GetBytes((float)i).CopyTo(d,160+i*4);
        var track=M2EffectTracks.Track(m,32)!;
        Assert.Equal(2,track["interpolation"]!.GetValue<int>());Assert.Equal(3,track["in"]!.AsArray().Count);
        Assert.Equal(3,track["values"]![1]![0]!.GetValue<float>());Assert.Equal(4,track["in"]![1]![0]!.GetValue<float>());Assert.Equal(5,track["out"]![1]![0]!.GetValue<float>());
    }
    [Fact]
    public void InvalidTrackArraysAreRejectedWithoutReadingOutsideSource()
    {
        var(d,m)=Source();BitConverter.GetBytes(uint.MaxValue).CopyTo(d,56);Assert.Null(M2EffectTracks.Track(m,32));
        Assert.Null(M2EffectTracks.Track(m,-1));Assert.Null(M2EffectTracks.Track(m,500));
    }
}
