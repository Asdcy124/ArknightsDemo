using Godot;
using System;

[Tool]
public partial class 游戏场景摄像机 : Camera2D
{
    [Export] public Node2D 瓦片地图;

    [ExportToolButton("更新摄像机位置")]
    public Callable 更新摄像机位置按钮 => Callable.From(更新摄像机位置);

    public void 更新摄像机位置()
    {
        if (瓦片地图 == null)
        {
            GD.PrintErr("瓦片地图为空");
            return;
        }

        bool 有瓦片 = false;
        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);
        foreach (Node 子节点 in 瓦片地图.GetChildren())
            收集瓦片范围(子节点, ref min, ref max, ref 有瓦片);
        if (!有瓦片)
        {
            GD.PrintErr("瓦片地图中没有绘制任何瓦片");
            return;
        }

        Vector2 全局中心 = (min + max) * 0.5f;
        GlobalPosition = 全局中心;
        GD.Print($"更新摄像机位置 成功: {GlobalPosition}");

        // 提示编辑器未保存
        if (Engine.IsEditorHint())
        {
            EditorInterface.Singleton.MarkSceneAsUnsaved();

            // 尝试触发视口重绘，部分情况下能让 Gizmo 更新
            // var viewport = EditorInterface.Singleton.GetEditorViewport2D();
            // viewport?.QueueRedraw();// “SubViewport”未包含“QueueRedraw”的定义
        }
    }

    private void 收集瓦片范围(Node 节点, ref Vector2 min, ref Vector2 max, ref bool 有瓦片)
    {
        if (节点 is TileMapLayer 瓦片图层)
        {
            Rect2I usedRect = 瓦片图层.GetUsedRect();
            //没有瓦片就跳过
            if (usedRect.Size == Vector2I.Zero)
                return;

            Vector2I start = usedRect.Position;
            Vector2I end = usedRect.End;
            Vector2 半格 = (瓦片图层.MapToLocal(Vector2I.One) - 瓦片图层.MapToLocal(Vector2I.Zero)) * 0.5f;

            Vector2[] 四角 = {
                瓦片图层.ToGlobal(瓦片图层.MapToLocal(new Vector2I(start.X, start.Y)) - 半格),
                瓦片图层.ToGlobal(瓦片图层.MapToLocal(new Vector2I(end.X, start.Y)) - 半格),
                瓦片图层.ToGlobal(瓦片图层.MapToLocal(new Vector2I(start.X, end.Y)) - 半格),
                瓦片图层.ToGlobal(瓦片图层.MapToLocal(new Vector2I(end.X, end.Y)) - 半格),
            };

            foreach (Vector2 点 in 四角)
            {
                min = min.Min(点);
                max = max.Max(点);
            }

            有瓦片 = true;
        }
    }

}