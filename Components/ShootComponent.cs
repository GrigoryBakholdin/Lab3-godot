using Godot;
using System;

[GlobalClass]
public partial class ShootComponent : Node
{
    private CharacterBody3D parentNode;
    // Запоминает владельца оружия.
    public override void _Ready()
    {
        parentNode = GetParent<CharacterBody3D>();
    }
    [Export] private VisibilityComponent visibilityComponent;

    [Export] private PackedScene BulletScane;

    [Export] public float ShootingCooldown = 1f;

    private Node3D Target;

    private float CooldownProgress = 0;

    // Ищет цель и выдерживает паузу между выстрелами.
    public override void _Process(double delta)
    {
        if (IsInstanceValid(Target))
        {
            if (CooldownProgress <= 0f)
            {
                CooldownProgress = ShootingCooldown;
                SpawnBullet();
            }
        }
        else if (visibilityComponent != null)
        {
            Target = visibilityComponent.GetTarget();
        }
        CooldownProgress -= (float)delta;
    }
    // Сцена башни задаёт пулю, а команда стрелка определяет её цели.
    private void SpawnBullet()
    {
        Bullet BulletInstance = BulletScane.Instantiate<Bullet>();
        BulletInstance.Position = parentNode.GlobalPosition;
        
        bool isAlly = parentNode.IsInGroup("ally");

        if (isAlly)
        {
            BulletInstance.damagingComponent.targetGroup = "enemy";

        }
        else
        {
            BulletInstance.damagingComponent.targetGroup = "ally";
        }
        parentNode.AddSibling(BulletInstance);

        if (IsInstanceValid(Target))
        {
            BulletInstance.LookAt(Target.Position);
        }
        
    }


}
