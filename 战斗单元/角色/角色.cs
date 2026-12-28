using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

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

    public override void _Ready()
    {
        base._Ready();

        图像 = GetNode<Sprite2D>("图像");
        图像.Texture = 源数据.图像;

        状态机管理器 = GetNode<角色状态机管理器>("状态机管理器");

        #region 属性

        再部署时间 = 源数据.再部署时间;
        部署费用 = 源数据.部署费用;
        最大阻挡数 = 源数据.阻挡数;

        #endregion
    }

    public new 角色状态机管理器 状态机管理器;

    #region 属性
    public int 再部署时间;
    public int 部署费用;




    #endregion

    #region 阻挡
    public Array<敌人> 阻挡的敌人Array = new();
    public Array<敌人> 未及时阻挡的敌人Array = new();
    public int 最大阻挡数;
    public int 当前阻挡数
    {
        get;
        private set
        {
            if (value < 0)
            {
                GD.PrintErr("阻挡数不能为 负数");
                return;
            }
            else if (value > 最大阻挡数)
            {
                GD.PrintErr("阻挡数不能 超过 最大阻挡数");
                return;
            }
            field = value;
        }
    }

    public bool 尝试增加阻挡数(敌人 敌人)
    {
        if (当前阻挡数 >= 最大阻挡数)
        {
            if (!未及时阻挡的敌人Array.Contains(敌人))
                未及时阻挡的敌人Array.Add(敌人);
            return false;
        }

        当前阻挡数++;
        阻挡的敌人Array.Add(敌人);
        状态机管理器.切换状态("角色_阻挡状态");

        敌人.阻挡开始(this);
        // 敌人位置偏移
        {
            Vector2 向量 = 敌人.GlobalPosition - GlobalPosition;

            int 偏角 = 当前阻挡数 % 2 == 1 ? GD.RandRange(-30, 0) : GD.RandRange(0, 30);
            向量 = 向量.Rotated(Mathf.DegToRad(偏角));

            敌人.GlobalPosition = GlobalPosition + 向量;
        }

        return true;
    }
    public bool 尝试减少阻挡数(敌人 敌人)
    {
        if (!阻挡的敌人Array.Contains(敌人))
        {
            GD.PrintErr($"尝试减少阻挡数()失败: {源数据.名称} 没有阻挡这个敌人 {敌人.Name}");
            return false;
        }

        当前阻挡数--;
        阻挡的敌人Array.Remove(敌人);
        敌人?.阻挡结束(this);

        //如果还有未及时阻挡的敌人, 就尝试阻挡他
        if (未及时阻挡的敌人Array.Count > 0 && 尝试增加阻挡数(未及时阻挡的敌人Array[0]))
        {
            //推移
            Vector2 向量 = 未及时阻挡的敌人Array[0].GlobalPosition - GlobalPosition;
            if (向量.Length() < 5f) 向量 = 向量.Normalized() * 5f;
            未及时阻挡的敌人Array[0].GlobalPosition = GlobalPosition + 向量;

            未及时阻挡的敌人Array.RemoveAt(0);
        }

        return true;
    }

    public void On_阻挡判断器_BodyEntered(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            //事件总线.全局单例.EmitSignal(事件总线.SignalName.阻挡开始, this, 敌人);

            尝试增加阻挡数(敌人);
        }
    }
    public void On_阻挡判断器_BodyExited(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            // 如果是阻挡的敌人
            if (阻挡的敌人Array.Contains(敌人))
                尝试减少阻挡数(敌人);

            // 未及时阻挡的敌人 已经离开了 自身的阻挡范围, 就不应该存在Array中
            else if (未及时阻挡的敌人Array.Contains(敌人))
                未及时阻挡的敌人Array.Remove(敌人);
        }
    }
    #endregion

    #region 攻击范围
    public Array<敌人> 攻击范围内的敌人Array = new();
    public void On_攻击范围判断器_BodyEntered(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            if (攻击范围内的敌人Array.Contains(敌人))
                return;

            攻击范围内的敌人Array.Add(敌人);
            状态机管理器.切换状态("角色_攻击状态");
        }
    }
    public void On_攻击范围判断器_BodyExited(Node2D body)
    {
        if (body is 敌人 敌人)
        {
            if (!攻击范围内的敌人Array.Contains(敌人))
            {
                GD.PrintErr("完啦, 你又干啥啦? 敌人走出范围了, Array里竟然没有?");
                return;
            }

            攻击范围内的敌人Array.Remove(敌人);
        }
    }

    #endregion

}
