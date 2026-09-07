using Godot;
using ScrollsAndSlots.Game.Core;

namespace ScrollsAndSlots.M0.World;

public sealed class LiveGearPalette
{
    private readonly Dictionary<string, ImageTexture> _textures = new();
    private readonly Queue<string> _order = new();
    public ImageTexture Texture(Texture2D original, string element)
    {
        string key = original.GetRid().Id + "/" + element;
        if (_textures.TryGetValue(key, out var cached)) return cached;
        using Image image = original.GetImage();
        if (image.IsCompressed()) image.Decompress();
        image.ClearMipmaps(); image.Convert(Image.Format.Rgba8);
        using Image changed = Recolor(image, element); changed.GenerateMipmaps();
        var texture = ImageTexture.CreateFromImage(changed); _textures[key] = texture; _order.Enqueue(key);
        while (_order.Count > 256) _textures.Remove(_order.Dequeue());
        return texture;
    }
    public static Image Recolor(Image original, string element)
    {
        var bytes = EquipmentRecolor.Rgba(original.GetData(), EquipmentRecolor.ElementRgb(element));
        return Image.CreateFromData(original.GetWidth(),original.GetHeight(),false,Image.Format.Rgba8,bytes);
    }
    public void Apply(Node3D root, string element)
    {
        foreach (var mesh in PackGltf.FindNodes<MeshInstance3D>(root))
            if (mesh.Mesh is not null)
                for (int i=0;i<mesh.Mesh.GetSurfaceCount();i++)
                    if (mesh.GetActiveMaterial(i) is BaseMaterial3D source && source.AlbedoTexture is { } original)
                    {
                        var material=(BaseMaterial3D)source.Duplicate(); material.AlbedoTexture=Texture(original,element);
                        mesh.SetSurfaceOverrideMaterial(i,material);
                    }
    }
    public void Clear() { _textures.Clear(); _order.Clear(); }
}
