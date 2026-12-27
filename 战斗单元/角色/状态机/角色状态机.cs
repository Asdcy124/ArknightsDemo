using Godot;
using System;

[GlobalClass]
public partial class 角色状态机 : 状态机
{
    public 角色 角色;

    public override void _Ready()
    {
        base._Ready();

        角色 = Owner as 角色;
    }
}
