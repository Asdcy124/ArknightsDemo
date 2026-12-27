using System;
using System.Linq;
using Godot;
using Godot.Collections;

public partial class 敌人 : 战斗单元
{
    #region 敌人数据资源
    [Export] public new 敌人数据资源 源数据;
    public float 移动速度 = 16f;
    #endregion

    public override void _Ready()
    {
        到达蓝门 += On_到达蓝门;

        状态机管理器 = GetNode<状态机管理器>("状态机管理器");

        if (初始红门位置 != null) GlobalPosition = 初始红门位置.GlobalPosition;

        for (int i = 0; i < 路径.Curve.PointCount; i++)
            路径点Array.Add(路径.ToGlobal(路径.Curve.GetPointPosition(i)));
        if (路径点Array.Count > 0)
            Velocity = GlobalPosition.DirectionTo(下一个路径点) * 移动速度;
    }

    public override void _PhysicsProcess(double delta)
    {
        //到达蓝门
        if (GlobalPosition.Round() == 目标蓝门标记点.GlobalPosition.Round())
        {
            Velocity = Vector2.Zero;
            this.EmitSignal(SignalName.到达蓝门);
            return;
        }

        MoveAndSlide();
    }


    #region 路径相关
    [ExportGroup("路径相关")]
    [Export] public Marker2D 初始红门位置;
    [Export] public Marker2D 目标蓝门标记点;
    [Export] public Path2D 路径;
    public Array<Vector2> 路径点Array = new();
    public Vector2 下一个路径点 => 路径点Array[0];//可能为空

    [Signal] public delegate void 到达蓝门EventHandler();
    public void On_到达蓝门()
    {
        GD.Print("到达蓝门");
        QueueFree();
    }

    #endregion

    public 状态机管理器 状态机管理器;

    #region 战斗相关
    public 角色战斗属性 战斗属性;
    public void 受到伤害(角色 攻击者, int 伤害量)
    {
        // 战斗属性.当前生命值 -= 伤害量;
        QueueFree();
    }

    public void 造成伤害(角色 被攻击者)
    {
        被攻击者.受到伤害(this, 战斗属性.当前攻击力);
    }

    public void 阻挡开始(角色 角色)
    {
        状态机管理器.切换状态("敌人_阻挡状态");
    }

    public void 阻挡结束(角色 角色)
    {
        状态机管理器.切换状态("敌人_空闲状态");
    }
    #endregion



}