using Godot;
using System;

[GlobalClass]
public partial class 战斗单元 : CharacterBody2D
{
    [ExportGroup("源数据")]
    [Export] public 战斗单元数据资源 源数据;

    public Sprite2D 图像;
    public override void _Ready()
    {
        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;

        // 战斗属性 = new(源数据);
        当前生命值 = 最大生命值 = 源数据.生命值;
        当前攻击力 = 源数据.攻击力;
        当前防御力 = 源数据.防御力;
        当前法术抗性 = 源数据.法术抗性;
    }

    #region 战斗相关

    #region 基础属性
    public int 最大生命值;
    public int 当前生命值
    {
        get;
        set
        {
            int 旧 = field;
            field = Math.Clamp(value, 0, 最大生命值);
            if (field == 旧) return;

            else if (field < 旧)
            {
                GD.Print($"{Name} 失去了 {Math.Abs(field - 旧)} 点生命值");
            }
            else
            {
                GD.Print($"{Name} 恢复了 {Math.Abs(field - 旧)} 点生命值");
            }

            if (field == 0)
            {
                GD.Print($"{Name} 死了");
                QueueFree();
            }
        }
    }


    public int 当前攻击力;
    public int 当前防御力;
    public int 当前法术抗性;
    #endregion

    public 角色战斗属性 战斗属性;
    public virtual void 受到伤害(战斗单元 攻击者, int 伤害量)
    {
        伤害量 -= 当前防御力;
        当前生命值 -= 伤害量;
    }

    public virtual void 造成伤害(战斗单元 被攻击者)
    {
        被攻击者.受到伤害(this, 当前攻击力);
    }

    #endregion


}
