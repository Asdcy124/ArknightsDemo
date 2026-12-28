using Godot;
using System;

[GlobalClass]
public partial class 战斗单元 : CharacterBody2D
{
    [ExportGroup("源数据")]
    [Export] public 战斗单元数据资源 源数据;

    public 状态机管理器 状态机管理器;

    public Sprite2D 图像;
    public override void _Ready()
    {
        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;

        #region 属性
        血条 = GetNode<ProgressBar>("血条");
        当前生命值 = 最大生命值 = 源数据.生命值;
        血条.MaxValue = 最大生命值; 血条.Value = 当前生命值;
        血条.Hide();

        当前攻击力 = 源数据.攻击力;
        当前防御力 = 源数据.防御力;
        当前法术抗性 = 源数据.法术抗性;

        攻击间隔 = 源数据.攻击间隔;
        #endregion
    }

    #region 战斗相关

    #region 属性
    public ProgressBar 血条;
    public int 最大生命值;
    public int 当前生命值
    {
        get;
        set
        {
            int 旧 = field;
            field = Math.Clamp(value, 0, 最大生命值);
            if (field == 旧) return;

            // else if (field < 旧)
            // {
            //     GD.Print($"{Name} 失去了 {Math.Abs(field - 旧)} 点生命值");
            // }
            // else
            // {
            //     GD.Print($"{Name} 恢复了 {Math.Abs(field - 旧)} 点生命值");
            // }

            血条.Value = field;
            血条.Show();

            if (field == 0)
            {
                // 名称特殊处理, 避免这种情况 @CharacterBody2D@2 
                string name = Name;
                int index = name.LastIndexOf('@');
                if (index != -1)
                    name = 源数据.名称 + name.Substring(index + 1);

                GD.Print($"{name} 死了");
                QueueFree();
            }
        }
    }


    public int 当前攻击力;
    public int 当前防御力;
    public int 当前法术抗性;


    public float 攻击间隔;
    #endregion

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
