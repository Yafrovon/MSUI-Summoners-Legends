using Godot;
namespace ScrollsAndSlots.M0.World;

public sealed partial class CharacterInstance
{
    public bool CombatReady { get; private set; }
    // Source M2 attachment identifiers, matching MSUIClient AttachedItemRenderer.
    // Legacy packs carry inventory family but not Item.dbc's sheath byte.
    public void SetCombatReady(bool ready)
    {
        CombatReady = ready;
        foreach (Node3D item in PackGltf.FindNodes<Node3D>(Root).Where(n => n.HasMeta("gear_slot")).ToArray())
        {
            string slot = item.GetMeta("gear_slot").AsString();
            if (slot is not ("MainHand" or "OffHand")) continue;
            int inventory = item.GetMeta("gear_inventory", 0).AsInt32();
            int hand = inventory == 14 ? 0 : inventory == 15 ? 2 : item.GetMeta("gear_hand_socket", slot == "MainHand" ? 1 : 2).AsInt32();
            int stowed = inventory == 14 ? 28 : inventory is 17 or 15 or 26 ? (slot == "MainHand" ? 26 : 27) : (slot == "MainHand" ? 32 : 33);
            int socketId = ready ? hand : stowed;
            Node? socket = Root.FindChild("Attachment_" + socketId, true, false);
            socket ??= Root.FindChild("Attachment_" + (slot == "MainHand" ? 26 : 27), true, false);
            if (socket is not null && item.GetParent() != socket)
            {
                item.GetParent().RemoveChild(item); socket.AddChild(item);
                item.Transform = Transform3D.Identity;
            }
            item.Transform = Transform3D.Identity;
            var stow = item.GetNodeOrNull<StowedEquipment>("StowedEquipment");
            if (stow is null) { stow = new StowedEquipment { Name = "StowedEquipment" }; item.AddChild(stow); }
            stow.Configure(Root, item, !ready, stowed is 32 or 33, inventory == 14);
            item.Visible = true;
        }
        if (_current is "Stand" or "HoldBow" or "HoldRifle" || _current?.StartsWith("Ready", StringComparison.Ordinal) == true) Play("Stand");
    }
    private string ReadyAnimation()
    {
        Node3D? main = PackGltf.FindNodes<Node3D>(Root).FirstOrDefault(n => n.HasMeta("gear_slot") && n.GetMeta("gear_slot").AsString() == "MainHand");
        int inventory = main?.GetMeta("gear_inventory", 0).AsInt32() ?? 0;
        string requested = main is null ? "ReadyUnarmed" : inventory switch { 15 => Has("HoldBow") ? "HoldBow" : "ReadyBow", 26 => Has("HoldRifle") ? "HoldRifle" : "ReadyRifle", 17 => main!.GetMeta("gear_weapon_class", "").AsString().Contains("Staff", StringComparison.OrdinalIgnoreCase) ? "Ready2HL" : "Ready2H", _ => "Ready1H" };
        return new[] { requested, "ReadyUnarmed", "Stand" }.FirstOrDefault(Has) ?? "Stand";
    }
}
