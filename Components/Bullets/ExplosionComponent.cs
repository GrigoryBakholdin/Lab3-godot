using Godot;
[GlobalClass]
public partial class ExplosionComponent : DamagingComponent
{

    [Export] private Area3D blastArea;
    private bool hasExploded;

    // Прямое попадание запускает урон по целям в отдельной области взрыва.
    public override void OnBodyEntered(Node node)
    {
        var bullet = GetParent();
        if (hasExploded || node == bullet || !node.IsInGroup(targetGroup))
            return;

        hasExploded = true;
        ApplyDamage(node);
        foreach (var body in blastArea.GetOverlappingBodies())
        {
            if (body != node && body != bullet && body.IsInGroup(targetGroup))
                ApplyDamage(body);
        }
        bullet.QueueFree();
    }
}
