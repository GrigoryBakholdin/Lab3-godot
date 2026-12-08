using Godot;
using System;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    private Node3D parentNode;
    // Запоминает владельца области.
    public override void _Ready()
    {
        parentNode = GetParent<CharacterBody3D>();
    }

    // Пустой обработчик кадра.
    public override void _Process(double delta)
    {
        
    }
    private Node3D currentTarget;
    // Ищет цель из противоположной команды в зоне обнаружения.
    public Node3D GetTarget()
    {
        
        foreach (var item in GetOverlappingBodies())
        {
            bool isAlly = parentNode.IsInGroup("ally");
            bool isEnemy = parentNode.IsInGroup("enemy");
            bool differentTeams = (isAlly && item.IsInGroup("enemy") || isEnemy && item.IsInGroup("ally"));

            if (item != parentNode && differentTeams && (!IsInstanceValid(currentTarget) || item.Position.DistanceTo(parentNode.Position) < currentTarget.Position.DistanceTo(parentNode.Position)))
            {
                currentTarget = item;
            }
        }
        return currentTarget;
    }
}
