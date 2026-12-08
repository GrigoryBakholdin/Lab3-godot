using Godot;
using System;

[GlobalClass]
public partial class Bullet : Node3D
{
	[Export] private float Speed = 100f;
	[Export] public DamagingComponent damagingComponent;



    // Двигает пулю вперёд.
    public override void _Process(double delta)
	{
		Position += -Transform.Basis.Z * Speed * (float)delta;
	}
}
	
