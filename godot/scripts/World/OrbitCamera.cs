using Godot;

namespace ScrollsAndSlots.M0.World;

/// <summary>
/// A focus-point camera for the hub and battle stages. With a mouse: right-drag
/// orbits, wheel zooms, middle-drag or WASD pans the focus across the ground.
/// With a touchscreen: one finger orbits, two fingers pinch to zoom and drag to
/// pan. Touch is read from the raw screen events rather than the emulated mouse,
/// which only ever synthesises a left button and so can reach none of the above.
/// </summary>
public partial class OrbitCamera : Camera3D
{
    public Vector3 Focus { get; set; }
    public float Distance { get; set; } = 28f;
    public float Yaw { get; set; } = Mathf.DegToRad(200f);
    public float Pitch { get; set; } = Mathf.DegToRad(32f);
    public float MinDistance { get; set; } = 6f;
    public float MaxDistance { get; set; } = 120f;
    public bool InputEnabled { get; set; } = true;
    public Func<float, float, float?>? GroundHeight { get; set; }

    private bool _orbiting;
    private bool _panning;
    private readonly Dictionary<int, Vector2> _fingers = new();
    private float _pinchDistance;
    private Vector2 _pinchMidpoint;
    private (Vector3 Focus, float Distance, float Yaw, float Pitch)? _glideFrom;
    private (Vector3 Focus, float Distance, float Yaw, float Pitch) _glideTo;
    private float _glideTime;
    private float _glideDuration;

    /// <summary>Ease the camera to a new framing over <paramref name="seconds"/>.</summary>
    public void GlideTo(Vector3 focus, float distance, float yawDegrees, float pitchDegrees, float seconds)
    {
        _glideFrom = (Focus, Distance, Yaw, Pitch);
        float targetYaw = Mathf.DegToRad(yawDegrees);
        while (targetYaw - Yaw > Mathf.Pi) targetYaw -= Mathf.Tau;
        while (targetYaw - Yaw < -Mathf.Pi) targetYaw += Mathf.Tau;
        _glideTo = (focus, Mathf.Clamp(distance, MinDistance, MaxDistance), targetYaw, Mathf.DegToRad(pitchDegrees));
        _glideTime = 0f;
        _glideDuration = Mathf.Max(0.05f, seconds);
    }

    public override void _Ready()
    {
        Near = 0.3f;
        Far = 1500f;
        Fov = 55f;
        Current = true;
        Apply();
    }

    public void LookAtFocus(Vector3 focus, float distance, float yawDegrees, float pitchDegrees)
    {
        _glideFrom = null;
        HOffset = 0;
        Focus = focus;
        Distance = Mathf.Clamp(distance, MinDistance, MaxDistance);
        Yaw = Mathf.DegToRad(yawDegrees);
        Pitch = Mathf.DegToRad(pitchDegrees);
        Apply();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (!InputEnabled) return;

        switch (@event)
        {
            case InputEventScreenTouch touch:
                if (touch.Pressed) _fingers[touch.Index] = touch.Position;
                else _fingers.Remove(touch.Index);
                ResetPinch();
                break;
            case InputEventScreenDrag drag:
                _fingers[drag.Index] = drag.Position;
                if (_fingers.Count == 1)
                {
                    Yaw -= drag.Relative.X * 0.006f;
                    Pitch = Mathf.Clamp(Pitch + drag.Relative.Y * 0.004f, Mathf.DegToRad(8f), Mathf.DegToRad(80f));
                    Apply();
                }
                else if (_fingers.Count >= 2)
                {
                    Pinch();
                }
                break;
            case InputEventMouseButton button:
                if (button.ButtonIndex == MouseButton.Right) _orbiting = button.Pressed;
                else if (button.ButtonIndex == MouseButton.Middle) _panning = button.Pressed;
                else if (button.ButtonIndex == MouseButton.WheelUp && button.Pressed) Zoom(-0.12f);
                else if (button.ButtonIndex == MouseButton.WheelDown && button.Pressed) Zoom(0.12f);
                break;
            case InputEventMouseMotion motion:
                if (_orbiting)
                {
                    Yaw -= motion.Relative.X * 0.006f;
                    Pitch = Mathf.Clamp(Pitch + motion.Relative.Y * 0.004f, Mathf.DegToRad(8f), Mathf.DegToRad(80f));
                    Apply();
                }
                else if (_panning)
                {
                    Pan(-motion.Relative.X * 0.03f * Distance / 28f, -motion.Relative.Y * 0.03f * Distance / 28f);
                }
                break;
        }
    }

    public override void _Process(double delta)
    {
        if (_glideFrom is { } from)
        {
            _glideTime += (float)delta;
            float t = Mathf.Clamp(_glideTime / _glideDuration, 0f, 1f);
            float eased = t * t * (3f - 2f * t);
            Focus = from.Focus.Lerp(_glideTo.Focus, eased);
            Distance = Mathf.Lerp(from.Distance, _glideTo.Distance, eased);
            Yaw = Mathf.Lerp(from.Yaw, _glideTo.Yaw, eased);
            Pitch = Mathf.Lerp(from.Pitch, _glideTo.Pitch, eased);
            Apply();
            if (t >= 1f) _glideFrom = null;
        }
        if (!InputEnabled) return;
        float speed = (float)delta * 18f * Mathf.Max(1f, Distance / 28f);
        float dx = 0f, dz = 0f;
        if (Input.IsKeyPressed(Key.W)) dz -= speed;
        if (Input.IsKeyPressed(Key.S)) dz += speed;
        if (Input.IsKeyPressed(Key.A)) dx -= speed;
        if (Input.IsKeyPressed(Key.D)) dx += speed;
        if (dx != 0f || dz != 0f) Pan(dx, dz);
    }

    /// <summary>Forget the pinch baseline so the next two-finger frame re-establishes it.</summary>
    private void ResetPinch() => _pinchDistance = 0f;

    /// <summary>Spread and pull of two fingers zooms; moving both together pans.</summary>
    private void Pinch()
    {
        Vector2 a = default;
        Vector2 b = default;
        int taken = 0;
        foreach (Vector2 position in _fingers.Values)
        {
            if (taken == 0) a = position;
            else if (taken == 1) b = position;
            else break;
            taken++;
        }
        if (taken < 2) return;

        float distance = a.DistanceTo(b);
        Vector2 midpoint = (a + b) / 2f;
        if (_pinchDistance <= 0.001f)
        {
            _pinchDistance = distance;
            _pinchMidpoint = midpoint;
            return;
        }

        if (distance > 0.001f) Zoom(_pinchDistance / distance - 1f);
        Vector2 slide = midpoint - _pinchMidpoint;
        if (slide.LengthSquared() > 0f)
            Pan(-slide.X * 0.03f * Distance / 28f, -slide.Y * 0.03f * Distance / 28f);
        _pinchDistance = distance;
        _pinchMidpoint = midpoint;
    }

    private void Zoom(float factor)
    {
        Distance = Mathf.Clamp(Distance * (1f + factor), MinDistance, MaxDistance);
        Apply();
    }

    private void Pan(float right, float forward)
    {
        var flatForward = new Vector3(-Mathf.Sin(Yaw), 0f, -Mathf.Cos(Yaw));
        var flatRight = new Vector3(flatForward.Z, 0f, -flatForward.X);
        Vector3 next = Focus + flatRight * right + flatForward * -forward;
        float? ground = GroundHeight?.Invoke(next.X, next.Z);
        if (ground is not null) next.Y = ground.Value;
        Focus = next;
        Apply();
    }

    private void Apply()
    {
        var offset = new Vector3(
            Mathf.Sin(Yaw) * Mathf.Cos(Pitch),
            Mathf.Sin(Pitch),
            Mathf.Cos(Yaw) * Mathf.Cos(Pitch)) * Distance;
        Vector3 eye = Focus + offset;
        LookAtFromPosition(eye, Focus, Vector3.Up);
    }
}
