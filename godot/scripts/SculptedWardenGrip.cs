using Godot;
using War;
namespace ScrollsAndSlots;

public partial class Valley
{
    // Turn the short awakened weapon out of the front greave. Preserve
    // the original hand pivot during the exchange.
    public void SeatWardenWeapon(Fighter owner)
    {
        if(owner.Kind!=76||!weapons.TryGetValue(owner.Id,out var item))
            throw new InvalidDataException("Scale Warden is missing a weapon");
        if(owner.Model!=8310)return;
        item.RotationDegrees=new(0,0,44);
        item.Scale=new(3.35f,1.89f,1.89f);
    }
}
