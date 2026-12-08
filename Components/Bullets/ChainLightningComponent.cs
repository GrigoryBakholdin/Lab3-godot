using Godot;
using System.Collections.Generic;
[GlobalClass]
public partial class ChainLightningComponent : DamagingComponent
{
    [Export] private float jumpRadius = 5f;
    [Export] private int maxJumps = 2;
    [Export] private float jumpDamageMultiplier = 0.7f;

    // Поражает цель и запускает цепочку скачков.
    public override void OnBodyEntered(Node node)
    {
        var bullet = GetParent();
        if (bullet.IsQueuedForDeletion() || node is not Node3D target ||
            target.IsQueuedForDeletion() || !target.IsInGroup(targetGroup))
            return;

        bullet.QueueFree();
        var candidates = GetTree().GetNodesInGroup(targetGroup);
        var hitTargets = new HashSet<Node3D> { target };
        float damageMultiplier = 1f;
        var origin = target.GlobalPosition;
        ApplyDamage(target);

        // Каждый скачок начинается от последней поражённой цели.
        for (int jump = 0; jump < maxJumps; jump++)
        {
            Node3D nearest = null;
            float nearestDistanceSquared = jumpRadius * jumpRadius;
            foreach (var candidate in candidates)
            {
                if (candidate is not Node3D body || body.IsQueuedForDeletion() ||
                    hitTargets.Contains(body))
                    continue;

                float distanceSquared = origin.DistanceSquaredTo(body.GlobalPosition);
                if (distanceSquared <= nearestDistanceSquared)
                {
                    nearest = body;
                    nearestDistanceSquared = distanceSquared;
                }
            }

            if (nearest == null)
                break;

            hitTargets.Add(nearest);
            origin = nearest.GlobalPosition;
            damageMultiplier *= jumpDamageMultiplier;
            ApplyDamage(nearest, damageMultiplier);
        }
    }
}
