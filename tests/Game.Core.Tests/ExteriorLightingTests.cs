using System.Numerics;
using Xunit;
namespace ScrollsAndSlots.Game.Core.Tests;
public class ExteriorLightingTests
{
    [Fact]
    public void ColorChannelsInterpolateIndependentlyAcrossMidnight()
    {
        var band = new ExteriorLightBand([6,18], [[1,0,0],[0,0,1]]);
        Assert.Equal(new float[]{.5f,0,.5f}, band.Sample(0));
        Assert.Equal(band.Sample(0), band.Sample(24));
        Assert.Equal(band.Sample(23), band.Sample(-1));
    }
    [Fact]
    public void RegionFalloffBlendsAndUnknownMapUsesGlobalDefault()
    {
        ExteriorLightSettings Settings(float value) => new(value,
            Enumerable.Range(0,18).Select(_ => new ExteriorLightBand([12],[[value,value,value]])).ToArray(),
            Enumerable.Range(0,6).Select(_ => new ExteriorLightBand([12],[[value]])).ToArray());
        var data = new ExteriorLightCatalog([new(1,0,[0,0,0],0,0,1),new(2,0,[100,0,0],10,30,2)], new(){{1,Settings(.2f)},{2,Settings(.8f)}});
        Assert.Equal(.8f,data.Resolve(0,new Vector3(100,0,0),12).Colors[0][0],4);
        Assert.Equal(.5f,data.Resolve(0,new Vector3(120,0,0),12).Colors[0][0],4);
        Assert.Equal(.2f,data.Resolve(0,new Vector3(130,0,0),12).Colors[0][0],4);
        Assert.Equal(.2f,data.Resolve(999,new Vector3(100,0,0),12).Colors[0][0],4);
        Assert.Equal(.5f,data.Resolve(0,new Vector3(120,0,0),12).Glow,4);
    }
}
