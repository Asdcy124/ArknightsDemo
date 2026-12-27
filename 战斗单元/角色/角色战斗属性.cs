using Godot;
using Godot.Collections;
using System;

public partial class 角色战斗属性
{
    public 角色战斗属性(角色数据资源 源数据)
    {


        再部署时间 = 源数据.再部署时间;
        部署费用 = 源数据.部署费用;
        攻击间隔 = 源数据.攻击间隔;

        攻击范围 = 源数据.攻击范围;
    }



    public int 再部署时间;
    public int 部署费用;

    

    public float 攻击间隔;

    public Array<Vector2I> 攻击范围;
}
