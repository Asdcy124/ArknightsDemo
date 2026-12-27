using Godot;
using System;

public partial class 角色_阻挡状态 : 角色状态机
{
    double 攻击间隔;
    public override void _PhysicsProcess(double delta)
    {
        if (角色.战斗属性.当前阻挡数 <= 0)
        {
            状态机管理器.切换状态("角色_空闲状态");
            return;
        }

        //攻击间隔 += delta;
        if (攻击间隔 >= 角色.战斗属性.攻击间隔)
        {
            攻击间隔 = 0;
            角色.造成伤害(角色.战斗属性.阻挡的敌人Array[0]);
        }
    }

    public override void 进入状态()
    {
        base.进入状态();

        GD.Print($"{角色.源数据.名称} 进入 阻挡状态");
    }

    public override void 退出状态()
    {
        base.退出状态();

        GD.Print($"{角色.源数据.名称} 退出 阻挡状态");
    }


}
