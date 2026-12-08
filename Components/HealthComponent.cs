using Godot;
using System;

[GlobalClass]
public partial class HealthComponent : Node
{
    [Signal] public delegate void DiedEventHandler();

	private Node3D parentNode;
    [Export]
    protected float MaxHealth { get; set; } = 100;
    protected float CurrentHealth { get; set; }

    // Устанавливает начальное здоровье.
    public override void _Ready()
    {
        parentNode = GetParent<CharacterBody3D>();
        CurrentHealth = MaxHealth;
    }

    // Снимает здоровье и проверяет гибель.
    public void TakeDamage(float damage)
    {
        if (parentNode.IsQueuedForDeletion())
            return;

        GD.Print("Получаю урон");
        CurrentHealth -= damage;
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }
    // Удаляет объект и сообщает о гибели.
    private void Die()
    {
        GD.Print("Смээээрть");
        parentNode.QueueFree();
        EmitSignal(SignalName.Died);
    }
	
}
