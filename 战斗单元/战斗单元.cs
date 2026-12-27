using Godot;
using System;

[GlobalClass]
public partial class 战斗单元 : CharacterBody2D
{
    [Export] public 战斗单元数据资源 源数据;

    public Sprite2D 图像;
    public override void _Ready()
    {
        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;
    }


}
