using Robust.Shared.GameStates;

namespace Content.Shared._Floof.Ropes.Components;

/// <summary>
///     Prevents entities with this component from having <see cref="CollisionWakeComponent"/> at all.
///     This is a workaround for some systems randomly enabling CollisionWake on mobs.
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class NoCollisionWakeComponent : Component
{
    [DataField]
    public bool CanCollide = true;
}
