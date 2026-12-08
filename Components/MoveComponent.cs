using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node
{
    private CharacterBody3D parentNode;
    // Находит тело врага.
    public override void _Ready()
    {
        parentNode = GetParent<CharacterBody3D>();
    }
    [Export] public float MoveSpeed = 100;
    [Export] public float AttackDistance = 5;
    [Export(PropertyHint.Range, "0,1,0.01")] private float _slowedSpeedMultiplier = 0.5f;
    [Export] private VisibilityComponent visibilityComponent;

    public Node3D Target;
    private double slowTimeRemaining;

    // Двигает врага и обновляет таймер замедления.
    public override void _Process(double delta)
    {
        Move(delta);
        slowTimeRemaining = Math.Max(0.0, slowTimeRemaining - delta);
    }

    // Повторное попадание продлевает замедление без накопления штрафа к скорости.
    public void ApplySlow(double duration)
    {
        slowTimeRemaining = Math.Max(slowTimeRemaining, duration);
    }

    // Выбирает направление движения.
    public void Move(double delta)
    {
        Vector3 targetPosition = parentNode.Position;
        if (IsInstanceValid(Target))
        {
            targetPosition = new Vector3(Target.Position.X, parentNode.Position.Y, Target.Position.Z);
        }
        else if (visibilityComponent != null)
        {
            Target = visibilityComponent.GetTarget();
        }
        
        else
        {
            targetPosition = new Vector3(0, parentNode.Position.Y, 0);
        }
        MoveToPosition(targetPosition,delta);
        

    }
    // Двигает врага к указанной точке.
    public void MoveToPosition(Vector3 targetPosition, double delta)
    {
        float speed = slowTimeRemaining > 0 ? MoveSpeed * _slowedSpeedMultiplier : MoveSpeed;
        parentNode.Velocity = (targetPosition-parentNode.Position).Normalized() * speed * (float)delta;
        if (parentNode.Position.DistanceTo(targetPosition) > AttackDistance)
        {
            parentNode.MoveAndSlide();
        }
    }
	
}
