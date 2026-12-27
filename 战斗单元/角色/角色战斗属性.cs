using Godot;
using Godot.Collections;
using System;

public partial class 角色战斗属性
{
    public 角色战斗属性(角色数据资源 源数据)
    {
        当前生命值 = 最大生命值 = 源数据.生命值;
        当前攻击力 = 源数据.攻击力;
        当前防御力 = 源数据.防御力;
        当前法术抗性 = 源数据.法术抗性;

        再部署时间 = 源数据.再部署时间;
        部署费用 = 源数据.部署费用;
        最大阻挡数 = 源数据.阻挡数;
        攻击间隔 = 源数据.攻击间隔;

        攻击范围 = 源数据.攻击范围;
    }

    #region 基础属性
    public int 最大生命值;
    public int 当前生命值;
    public int 当前攻击力;
    public int 当前防御力;
    public int 当前法术抗性;
    #endregion

    public int 再部署时间;
    public int 部署费用;

    #region 阻挡
    public int 最大阻挡数;
    public int 当前阻挡数;
    public Array<敌人> 阻挡的敌人Array = new();
    #endregion

    public float 攻击间隔;

    public Array<Vector2I> 攻击范围;
}
