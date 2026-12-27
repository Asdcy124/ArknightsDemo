using Godot;
using System;

public partial class 事件总线 : Node
{
    public static 事件总线 全局单例;
    public override void _Ready()
    {
        if (全局单例 == null)
            全局单例 = this;
    }

    [Signal] public delegate void 阻挡开始EventHandler(战斗单元 阻挡者, 战斗单元 被阻挡者);
    [Signal] public delegate void 阻挡结束EventHandler(战斗单元 阻挡者, 战斗单元 被阻挡者);
}

/*  清单:
    
*/