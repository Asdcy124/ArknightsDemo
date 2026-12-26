using Godot;
using Godot.Collections;
using System;

public partial class 敌人生成器 : Node2D
{
    [Export] public Node2D 敌人结点存放处;
    [Export] public Marker2D 初始红门位置;
    [Export] public Marker2D 目标蓝门标记点;
    [Export] public Path2D 路径;

    /// <summary>
    /// 要求在编辑器中按时间排序
    /// </summary>
    [Export] public Array<敌人生成器资源> 敌人生成器资源Array;
    public Array<float> 时间Array = new();
    public override void _Ready()
    {
        foreach (敌人生成器资源 资源 in 敌人生成器资源Array)
            时间Array.Add(资源.时间);
    }

    public double 时间;
    public override void _Process(double delta)
    {
        //所有敌人都生成完毕
        if (时间Array.Count <= 0)
        {
            SetProcess(false);
            // QueueFree(); // 路径结点还在你下面呢.
            return;
        }

        时间 += delta;
        //生成敌人
        if (时间 >= 时间Array[0])
        {
            敌人 敌人 = 敌人生成器资源Array[0].敌人.Instantiate<敌人>();
            敌人.初始红门位置 = 初始红门位置;
            敌人.目标蓝门标记点 = 目标蓝门标记点;
            敌人.路径 = 路径;
            敌人结点存放处.AddChild(敌人);

            敌人生成器资源Array.RemoveAt(0);
            时间Array.RemoveAt(0);
        }
    }

}
