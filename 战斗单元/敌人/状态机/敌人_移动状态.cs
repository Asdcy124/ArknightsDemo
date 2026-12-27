using Godot;
using System;

public partial class 敌人_移动状态 : 敌人状态机
{
    // 没必要, 因为: 只是修改Velocity, 没有对位置直接调整

    // public override void _Ready()
    // {
    //     base._Ready();

    //     //将物理帧处理先于Owner结点, 避免物理碰撞出错
    //     // ProcessPhysicsPriority = -1;
    // }

    public override void _PhysicsProcess(double delta)
    {
        // 到达路径点
        if (敌人.GlobalPosition.Round() == 敌人.下一个路径点.Round())
        {
            敌人.路径点Array.RemoveAt(0);
            // 无路径点时, 那完蛋了
            if (敌人.路径点Array.Count == 0)    // 1.到达蓝门 2.无路可走
                状态机管理器.切换状态("敌人_空闲状态");
            // 向下一个路径点移动
            else 敌人.Velocity = 敌人.GlobalPosition.DirectionTo(敌人.下一个路径点) * 敌人.移动速度;
        }
    }

    public override void 进入状态()
    {
        base.进入状态();

        // 向下一个路径点移动
        if (敌人.路径点Array.Count > 0)
            敌人.Velocity = 敌人.GlobalPosition.DirectionTo(敌人.下一个路径点) * 敌人.移动速度;
    }


    public override void 退出状态()
    {
        base.退出状态();

        敌人.Velocity = Vector2.Zero;
    }


}
