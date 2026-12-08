using Godot;
using System;
[GlobalClass]
public partial class DamagingComponent : Area3D
{
    [Export] private float DamageAmount = 30f;
    [Export] public string targetGroup = "enemy";
    private Node ParentNode;
    // Подключает обработчик столкновений.
    public override void _Ready()
    {
        ParentNode = GetParent();
        BodyEntered += OnBodyEntered;
    }
    // Наносит контактный урон и удаляет владельца.
    public virtual void OnBodyEntered (Node node)
    {
        if (node.IsInGroup(targetGroup) && node != ParentNode)
        {
            foreach (var body in GetOverlappingBodies())
            {
                if (body != ParentNode && body.IsInGroup(targetGroup))
                {
                    ApplyDamage(body);
                }
            }
            ParentNode.QueueFree();
        }
    }
    // Передаёт урон компоненту здоровья цели.
    public void ApplyDamage(Node damagedBody)
    {
        ApplyDamage(damagedBody, 1f);
    }

    // Наносит урон с учётом множителя.
    protected void ApplyDamage(Node damagedBody, float damageMultiplier)
    {
        foreach (Node component in damagedBody.GetChildren())
        {
            if (component is HealthComponent heathComponent)
            {
                heathComponent.TakeDamage(DamageAmount * damageMultiplier);
            }
        }
    }
    
}
