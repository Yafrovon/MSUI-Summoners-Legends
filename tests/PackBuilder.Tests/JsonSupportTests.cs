using System.Text;
using ScrollsAndSlots.PackBuilder.Packaging;

namespace ScrollsAndSlots.PackBuilder.Tests;

public sealed class JsonSupportTests
{
    [Fact]
    public void CanonicalizeDocument_SortsEveryObjectAndPreservesArrayOrder()
    {
        byte[] source = Encoding.UTF8.GetBytes(
            """ { "z": 1, "nested": { "b": true, "a": null }, "array": [3, 2, 1] } """);

        string canonical = Encoding.UTF8.GetString(JsonSupport.CanonicalizeDocument(source));

        Assert.Equal(
            "{\"array\":[3,2,1],\"nested\":{\"a\":null,\"b\":true},\"z\":1}",
            canonical);
    }
}
