using UnityEngine;
using UnityEngine.UI;

public class UIOrbitController : MonoBehaviour
{
    public OrbitRenderer[] planetOrbits;   // 行星轨道的渲染器数组
    public Button toggleOrbitButton;       // 控制轨道显示/隐藏的按钮
    private bool isOrbitVisible = true;    // 轨道是否可见的状态

    void Start()
    {
        // 初始化按钮事件
        if (toggleOrbitButton != null)
        {
            toggleOrbitButton.onClick.AddListener(ToggleOrbitVisibility);
            // 初始化按钮文本
            toggleOrbitButton.GetComponentInChildren<Text>().text = isOrbitVisible ? "Hide Orbits" : "Show Orbits";
        }
    }

    // 切换轨道的显现与消失
    void ToggleOrbitVisibility()
    {
        isOrbitVisible = !isOrbitVisible;  // 切换当前轨道状态

        // 更新所有行星轨道的可见性
        foreach (var orbit in planetOrbits)
        {
            orbit.ToggleOrbitVisibility(isOrbitVisible);
        }

        // 更新按钮文本
        toggleOrbitButton.GetComponentInChildren<Text>().text = isOrbitVisible ? "Hide Orbits" : "Show Orbits";
    }
}

