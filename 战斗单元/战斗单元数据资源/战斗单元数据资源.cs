using Godot;
using System;

[GlobalClass]
public partial class 战斗单元数据资源 : Resource
{
    [Export] public Texture2D 图像;
    [Export] public string 名称;

    [ExportGroup("属性")]
    [Export] public int 生命值;
    [Export] public int 攻击力;
    [Export] public int 防御力;
    [Export] public int 法术抗性;
    
    [Export] public float 攻击间隔 = 2f;
}
