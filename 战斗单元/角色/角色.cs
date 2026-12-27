using Godot;
using System;

public partial class 角色 : 战斗单元
{
    [Export] public new 角色数据资源 源数据;
    public 角色战斗属性 战斗属性;

    public override void _Ready()
    {
        战斗属性 = new(源数据);

        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;

        状态机管理器 = GetNode<状态机管理器>("状态机管理器");
    }


    public 状态机管理器 状态机管理器;
    public void On_阻挡判断器_BodyEntered(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            //事件总线.全局单例.EmitSignal(事件总线.SignalName.阻挡开始, this, 敌人);
            if (战斗属性.当前阻挡数 >= 战斗属性.最大阻挡数)
            {
                return;
            }
            战斗属性.当前阻挡数++;
            战斗属性.阻挡的敌人Array.Add(敌人);
            状态机管理器.切换状态("角色_阻挡状态");

            敌人.阻挡开始(this);
        }
    }
    public void On_阻挡判断器_BodyExited(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            if (!战斗属性.阻挡的敌人Array.Contains(敌人))
            {
                return;
            }
            战斗属性.当前阻挡数--;
            战斗属性.阻挡的敌人Array.Remove(敌人);

            敌人.阻挡结束(this);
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
