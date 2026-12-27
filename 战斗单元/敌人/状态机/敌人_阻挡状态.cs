using Godot;
using System;

public partial class 敌人_阻挡状态 : 敌人状态机
{
    double 攻击间隔;
    public override void _PhysicsProcess(double delta)
    {
        if (敌人.阻挡的角色 == null)
        {
            状态机管理器.切换状态("敌人_空闲状态");
            return;
        }

        攻击间隔 += delta;
        if (攻击间隔 >= 敌人.攻击间隔)
        {
            攻击间隔 = 0;
            敌人.造成伤害(敌人.阻挡的角色);
        }
    }

}
