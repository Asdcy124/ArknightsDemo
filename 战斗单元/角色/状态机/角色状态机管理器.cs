using Godot;
using System;

public partial class 角色状态机管理器 : 状态机管理器
{
    public override void 切换状态(string 下个状态)
    {
        if (当前状态 is 角色_阻挡状态 && 下个状态 == "角色_攻击状态")
        {
            return;
        }

        base.切换状态(下个状态);
    }

}
