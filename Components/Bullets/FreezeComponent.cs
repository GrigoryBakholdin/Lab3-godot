using Godot;
[GlobalClass]
public partial class FreezeComponent : DamagingComponent
{
    [Export] private float slowDuration = 2f;

    // Наносит урон и замедляет цель.
    public override void OnBodyEntered(Node node)
    {
        var bullet = GetParent();
        if (bullet.IsQueuedForDeletion() || node == bullet || !node.IsInGroup(targetGroup))
            return;

        bullet.QueueFree();
        ApplyDamage(node);
        foreach (var component in node.GetChildren())
        {
            if (component is MoveComponent movement)
                movement.ApplySlow(slowDuration);
        }
    }
}
