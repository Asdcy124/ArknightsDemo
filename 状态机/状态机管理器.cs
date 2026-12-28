using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

[GlobalClass]
public partial class 状态机管理器 : Node
{
    [Export] public 状态机 初始状态;
    public override void _Ready()
    {
        状态机数组 = GetChildren().OfType<状态机>().ToArray();
        状态机字典 = 状态机数组.ToDictionary(状态机 => 状态机.Name.ToString());
        // GD.Print(string.Join("\n", 状态机字典.Select(kv => $"{kv.Key} => {kv.Value?.Name}")));

        当前状态 = 初始状态;
        当前状态.进入状态();
    }


    public 状态机[] 状态机数组;
    public Dictionary<string, 状态机> 状态机字典;
    public 状态机 当前状态;
    public virtual void 切换状态(string 下个状态)
    {
        if (!状态机字典.ContainsKey(下个状态))
        {
            GD.PrintErr($"{Owner.Name} 不存在 {下个状态} 这个状态");
            return;
        }
        if (当前状态 == 状态机字典[下个状态]) return;

        当前状态.退出状态();
        当前状态 = 状态机字典[下个状态];
        当前状态.进入状态();
    }

    public 状态机共享数据 状态机共享数据;
    public void 同步共享数据(状态机共享数据 共享数据)
    {
        状态机共享数据 = 共享数据;
        GD.Print("状态机共享数据 == null");
        foreach (状态机 状态机 in 状态机数组)
            状态机.共享数据 = 共享数据;
    }

}
