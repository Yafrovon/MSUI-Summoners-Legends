using Godot;

namespace ScrollsAndSlots.M0;

/// <summary>Drag from any descendant, including a button, without activating it.</summary>
public partial class DragScrollContainer : ScrollContainer
{
    private bool _held, _dragging;
    private Vector2 _start;
    private int _initial;
    private readonly List<BaseButton> _suspended = [];
    private float _velocity;
    public override void _Input(InputEvent input)
    {
        if (!IsVisibleInTree()) return;
        if (input is InputEventMouseButton { ButtonIndex: MouseButton.Left } mouse)
        {
            if (mouse.Pressed)
            {
                if (!GetGlobalRect().HasPoint(mouse.Position)) return;
                _held = true; _dragging = false; _start = mouse.Position;
                _initial = ScrollVertical; _velocity = 0;
            }
            else if (_held)
            {
                _held = false;
                if (_dragging)
                {
                    GetViewport().SetInputAsHandled();
                    foreach (var button in _suspended)
                        if (GodotObject.IsInstanceValid(button)) button.Disabled = false;
                    _suspended.Clear(); _dragging = false;
                }
            }
        }
        else if (_held && input is InputEventMouseMotion motion)
        {
            float distance = motion.Position.Y - _start.Y;
            if (!_dragging && Math.Abs(distance) < 8) return;
            if (!_dragging)
            {
                _dragging = true;
                Suspend(this);
            }
            ScrollVertical = _initial - (int)distance;
            _velocity = -motion.Relative.Y / Math.Max(.008f, (float)GetProcessDeltaTime());
            GetViewport().SetInputAsHandled();
        }
    }
    private void Suspend(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            if (child is BaseButton { Disabled: false } button)
            { _suspended.Add(button); button.Disabled = true; }
            Suspend(child);
        }
    }
    public override void _Process(double delta)
    {
        if (_held || Math.Abs(_velocity) < 12) return;
        int old = ScrollVertical;
        ScrollVertical += (int)(_velocity * delta);
        _velocity *= MathF.Exp(-9 * (float)delta);
        if (ScrollVertical == old) _velocity = 0;
    }
}
