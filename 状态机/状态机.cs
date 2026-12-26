using Godot;
using System;

/// <summary>
/// 必须为状态机管理器的子结点, 才能正常工作
/// </summary>
[GlobalClass]
public partial class 状态机 : Node, I_状态机
{
    public 状态机管理器 状态机管理器;
    public 状态机共享数据 共享数据;
    public override void _Ready()
    {
        SetPhysicsProcess(false);
        SetProcess(false);

        状态机管理器 = GetParent<状态机管理器>();
    }

    public virtual void 进入状态()
    {
        // GD.Print($"进入状态: {Name}");
        SetPhysicsProcess(true);
        SetProcess(false);
    }
    public virtual void 退出状态()
    {
        // GD.Print($"退出状态: {Name}");
        SetPhysicsProcess(false);
        SetProcess(false);
    }
}
