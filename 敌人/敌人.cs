using System;
using System.Linq;
using Godot;
using Godot.Collections;

public partial class 敌人 : CharacterBody2D
{
    [Export] public Marker2D 初始红门位置;
    [Export] public Marker2D 目标蓝门标记点;
    [Export] public Path2D 路径;
    public Array<Vector2> 路径点Array = new();
    public Vector2 下一个路径点 => 路径点Array[0];//可能为空
    [Export] public float 移动速度 = 80f;
    public override void _Ready()
    {
        到达蓝门 += On_到达蓝门;

        if (初始红门位置 != null) GlobalPosition = 初始红门位置.GlobalPosition;

        for (int i = 0; i < 路径.Curve.PointCount; i++)
            路径点Array.Add(路径.ToGlobal(路径.Curve.GetPointPosition(i)));
        if (路径点Array.Count > 0)
            Velocity = GlobalPosition.DirectionTo(下一个路径点) * 移动速度;
    }


    public override void _PhysicsProcess(double delta)
    {
        //到达蓝门
        if (GlobalPosition.Round() == 目标蓝门标记点.GlobalPosition.Round())
        {
            Velocity = Vector2.Zero;
            this.EmitSignal(SignalName.到达蓝门);
            return;
        }

        //向下一个路径点移动
        if (GlobalPosition.Round() == 下一个路径点.Round())
        {
            路径点Array.RemoveAt(0);
            if (路径点Array.Count == 0) Velocity = Vector2.Zero;
            else Velocity = GlobalPosition.DirectionTo(下一个路径点) * 移动速度;
        }

        MoveAndSlide();
    }

    [Signal] public delegate void 到达蓝门EventHandler();
    public void On_到达蓝门()
    {
        GD.Print("到达蓝门");
        QueueFree();
    }
}