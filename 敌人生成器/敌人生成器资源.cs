using Godot;
using System;

[GlobalClass]
public partial class 敌人生成器资源 : Resource
{
    [Export] public PackedScene 敌人;
    // [Export] public NodePath 初始红门位置;
    // [Export] public NodePath 目标蓝门标记点;
    // [Export] public NodePath 路径;
    [Export] public float 时间;
}
