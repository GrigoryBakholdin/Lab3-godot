using Godot;
using System;
[GlobalClass]
public partial class ControllerComponent : Node
{
    [Export] Camera3D PlayerCamera;
    [Export] PackedScene Blueprint;
    private Node3D BlueprintInstance;
    private CharacterBody3D ParentNode;

    private Vector3 MoveDirection;

    [Export] private float _moveSpeed = 50f;
    [Export] private float _cameraOffsetDivisor = 100f;
    [Export] private float _aimPlaneDistance = 0.15f;
    private Plane GamePlane;

    [Export] PackedScene BulletScene;
    [Export] PackedScene tower1Scene;
    [Export] PackedScene tower2Scene;
    [Export] PackedScene tower3Scene;
    [Export] PackedScene tower4Scene;
    [Export] PackedScene enemyScene;
   

    private bool BuildingStatus = false;

    // Находит игрока и задаёт плоскость прицеливания.
    public override void _Ready()
    {
        ParentNode = GetParent<CharacterBody3D>();
        GamePlane = new Plane(Vector3.Down, _aimPlaneDistance);
    }
    
    // Показывает чертёж.
    private void TowerBuilding()
    {
        if (IsInstanceValid(BlueprintInstance))
        {
            return;
        }
        BlueprintInstance = Blueprint.Instantiate<Node3D>();
        ParentNode.AddSibling(BlueprintInstance);
        BlueprintInstance.Position = ParentNode.GlobalPosition;
    }
  
    // Обрабатывает управление игроком.
    public override void _Process(double delta)
    {
        Vector2 movement = Input.GetVector("a", "d", "w", "s");
        ParentNode.Velocity = new Vector3(movement.X, 0, movement.Y) * _moveSpeed;
        ParentNode.MoveAndSlide();
        Vector2 mouseOffset = GetViewport().GetMousePosition() - (Vector2)DisplayServer.WindowGetSize() / 2f;
        PlayerCamera.HOffset = mouseOffset.X / _cameraOffsetDivisor;
        PlayerCamera.VOffset = -mouseOffset.Y / _cameraOffsetDivisor;

        if (Input.IsActionJustPressed("click") && !BuildingStatus)
        {
            SpawnBullet();
        }
        if (Input.IsActionJustPressed("build"))
        {
            BuildingStatus = true;
            TowerBuilding();
        }
        if (Input.IsActionJustPressed("tower1"))
            PlaceTower(tower1Scene);
        else if (Input.IsActionJustPressed("tower2"))
            PlaceTower(tower2Scene);
        else if (Input.IsActionJustPressed("tower3"))
            PlaceTower(tower3Scene);
        else if (Input.IsActionJustPressed("tower4"))
            PlaceTower(tower4Scene);
        else if (Input.IsActionJustPressed("place_enemy"))
            PlaceTower(enemyScene);


        ParentNode.GetNode<Node3D>("MeshInstance3D").LookAt(PlanePosition(GetViewport().GetMousePosition()));

        if (IsInstanceValid(BlueprintInstance))
        {
            BlueprintInstance.Position = PlanePosition(GetViewport().GetMousePosition());
        }
        if (Input.IsActionJustPressed("exit"))
        {
            GetTree().Quit();
        }

    }
    // Устанавливает выбранную сцену на место чертежа и завершает режим строительства.
    private void PlaceTower(PackedScene scene)
    {
        if (!BuildingStatus || !IsInstanceValid(BlueprintInstance) || scene == null)
            return;

        var tower = scene.Instantiate<CharacterBody3D>();
        ParentNode.AddSibling(tower);
        tower.GlobalPosition = BlueprintInstance.GlobalPosition;

        BlueprintInstance.QueueFree();
        BlueprintInstance = null;
        BuildingStatus = false;
    }

    // Находит точку под курсором.
    public Vector3 PlanePosition(Vector2 Coord)
    {
        return (Vector3)GamePlane.IntersectsRay(GetViewport().GetCamera3D().ProjectRayOrigin(Coord), GetViewport().GetCamera3D().ProjectRayNormal(Coord));
    }

    // Стреляет в сторону курсора.
    private void SpawnBullet()
    {
        Bullet BulletInstance = BulletScene.Instantiate<Bullet>();
        BulletInstance.Position = ParentNode.GlobalPosition;

        bool isAlly = ParentNode.IsInGroup("ally");
        if (isAlly)
        {
            BulletInstance.damagingComponent.targetGroup = "enemy";
        }
        else
        {
            BulletInstance.damagingComponent.targetGroup = "ally";
        }

        ParentNode.AddSibling(BulletInstance);
        BulletInstance.LookAt(PlanePosition(GetViewport().GetMousePosition()));
    }
    
}
