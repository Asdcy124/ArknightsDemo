using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class 角色数据资源 : 战斗单元数据资源
{
    [Export] public int 再部署时间 = 100;
    [Export] public int 部署费用;
    [Export] public int 阻挡数;

    /// <summary>
    /// 默认朝右,(0,0)为中心. 例如满级克罗丝:<br/>
    /// (0,-1) (1,-1) (2,-1) (3,-1)<br/>
    /// <c>(0,0)</c> (1,0) (2,0) (3,0)<br/>
    /// (0,1) (1,1) (2,1) (3,1)<br/>
    /// </summary>
    [Export] public Array<Vector2I> 攻击范围;
}
