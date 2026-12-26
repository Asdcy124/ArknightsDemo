using Godot;
using System;

public partial class 移动状态 : 敌人状态机
{
    public override void _Ready()
    {
        base._Ready();

        //将物理帧处理先于Owner结点, 避免物理碰撞出错
        ProcessPhysicsPriority = -1;
    }


    public override void _PhysicsProcess(double delta)
    {
        //向下一个路径点移动
        if (敌人.GlobalPosition.Round() == 敌人.下一个路径点.Round())
        {
            敌人.路径点Array.RemoveAt(0);
            if (敌人.路径点Array.Count == 0) 敌人.Velocity = Vector2.Zero;
            else 敌人.Velocity = 敌人.GlobalPosition.DirectionTo(敌人.下一个路径点) * 敌人.移动速度;
        }
    }

}
