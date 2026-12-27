using Godot;
using Godot.Collections;
using System;

public partial class 角色 : 战斗单元
{
    [Export]
    public new 角色数据资源 源数据
    {
        get;
        set
        {
            if (field == value) return;

            field = value;
            base.源数据 = value;
        }
    }
    public new 角色战斗属性 战斗属性
    {
        get;
        set
        {
            field = value;
            base.战斗属性 = value;
        }
    }

    public override void _Ready()
    {
        base._Ready();

        战斗属性 = new(源数据);

        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;

        状态机管理器 = GetNode<状态机管理器>("状态机管理器");

        
        最大阻挡数 = 源数据.阻挡数;
    }


    public 状态机管理器 状态机管理器;

    #region 阻挡
    public Array<敌人> 阻挡的敌人Array = new();
    public Array<敌人> 未及时阻挡的敌人Array = new();
    public int 最大阻挡数;
    public int 当前阻挡数
    {
        get;
        set
        {
            int 旧 = field;
            field = Math.Clamp(value, 0, 最大阻挡数);
            if (field == 旧) return;

            else if (field < 旧)
            {
                if (未及时阻挡的敌人Array.Count > 0)
                {
                    On_阻挡判断器_BodyEntered(未及时阻挡的敌人Array[0]);
                    未及时阻挡的敌人Array.RemoveAt(0);
                }
            }
        }
    }

    public void On_阻挡判断器_BodyEntered(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            //事件总线.全局单例.EmitSignal(事件总线.SignalName.阻挡开始, this, 敌人);
            if (当前阻挡数 >= 最大阻挡数)
            {
                未及时阻挡的敌人Array.Add(敌人);
                return;
            }
            当前阻挡数++;
            阻挡的敌人Array.Add(敌人);
            状态机管理器.切换状态("角色_阻挡状态");

            敌人.阻挡开始(this);
        }
    }
    public void On_阻挡判断器_BodyExited(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            if (!阻挡的敌人Array.Contains(敌人))
            {
                if (未及时阻挡的敌人Array.Contains(敌人))
                {
                    未及时阻挡的敌人Array.Remove(敌人);
                }
                return;
            }
            当前阻挡数--;
            阻挡的敌人Array.Remove(敌人);
            GD.Print("这个敌人死了吧?");

            敌人?.阻挡结束(this);
        }
    }
    #endregion



    #region 战斗相关
    #endregion

}
