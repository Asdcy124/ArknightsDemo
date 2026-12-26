using Godot;
using System;

public partial class 角色 : Area2D
{
    [Export] public 角色数据资源 源数据;
    public 角色战斗属性 战斗属性;

    public Sprite2D 图像;

    public override void _Ready()
    {
        战斗属性 = new(源数据);

        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;

        状态机管理器 = GetNode<状态机管理器>("状态机管理器");
    }


    public 状态机管理器 状态机管理器;
    public void On_BodyEntered(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            战斗属性.当前阻挡数++;
            战斗属性.阻挡的敌人Array.Add(敌人);
            状态机管理器.切换状态("角色_阻挡状态");

            敌人.受到阻挡(this);
        }
    }
    public void On_BodyExited(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            战斗属性.当前阻挡数--;
            战斗属性.阻挡的敌人Array.Remove(敌人);
        }
    }

    #region 战斗相关
    public void 受到伤害(敌人 攻击者, int 伤害量)
    {
        战斗属性.当前生命值 -= 伤害量;
    }

    public void 造成伤害(敌人 被攻击者)
    {
        被攻击者.受到伤害(this, 战斗属性.当前攻击力);
    }
    #endregion

}
