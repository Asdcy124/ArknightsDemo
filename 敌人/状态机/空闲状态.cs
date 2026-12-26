using Godot;
using System;

public partial class 空闲状态 : 敌人状态机
{
	public override void _PhysicsProcess(double delta)
	{
		if (敌人.路径点Array.Count > 0)
			状态机管理器.切换状态("移动状态");
	}

}
