using System.Collections.Generic;
using UnityEngine;

public class OrbitRenderer : MonoBehaviour
{
    public LineRenderer lineRenderer;            // 用于绘制轨道的LineRenderer组件
    public int maxPositions = 1000;              // 轨道的最大点数，避免记录过多点
    private List<Vector3> positions = new List<Vector3>();  // 存储行星位置的列表

    void Start()
    {
        lineRenderer = gameObject.AddComponent<LineRenderer>();
        lineRenderer.widthMultiplier = 0.05f;    // 轨道线条的宽度
        lineRenderer.useWorldSpace = true;

        // 设置LineRenderer的材质和颜色
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.white;
        lineRenderer.endColor = Color.white;
    }

    // 每帧添加计算出的行星位置到轨道中
    public void AddPosition(Vector3 newPosition)
    {
        // 如果轨道点数达到上限，移除最早的点
        if (positions.Count >= maxPositions)
        {
            positions.RemoveAt(0);
        }

        // 将新的位置添加到列表中
        positions.Add(newPosition);

        // 更新LineRenderer的点数和位置
        lineRenderer.positionCount = positions.Count;
        lineRenderer.SetPositions(positions.ToArray());
    }

    // 控制轨道的显现与消失
    public void ToggleOrbitVisibility(bool isVisible)
    {
        lineRenderer.enabled = isVisible;
    }
}
