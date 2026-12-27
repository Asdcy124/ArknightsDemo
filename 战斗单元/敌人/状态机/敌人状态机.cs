using Godot;
using System;

[GlobalClass]
public partial class 敌人状态机 : 状态机
{
    public 敌人 敌人;

    public override void _Ready()
    {
        base._Ready();

        敌人 = Owner as 敌人;
    }

}
