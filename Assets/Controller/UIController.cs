using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Slider timeSpeedSlider;    // 控制时间流速的滑动条
    public Slider scaleSlider;        // 控制视角缩放的滑动条
    public Text timeSpeedValueText;   // 显示时间流速的文本
    public Text scaleValueText;       // 显示缩放比例的文本

    public SolarSystemController solarSystemController;  // 引用太阳系控制器
    public Camera mainCamera;         // 引用摄像机

    private float defaultFieldOfView;  // 摄像机的默认视野（FOV）

    void Start()
    {
        // 初始化滑动条的默认值
        if (timeSpeedSlider != null)
        {
            timeSpeedSlider.value = solarSystemController.daysPerFrame;  // 初始化为daysPerFrame的值
            timeSpeedValueText.text = "Time Speed: " + timeSpeedSlider.value.ToString("F2");
        }

        if (scaleSlider != null && mainCamera != null)
        {
            defaultFieldOfView = mainCamera.fieldOfView;  // 获取透视摄像机的默认视野（FOV）
            scaleSlider.value = 1f;  // 默认缩放比例为1
            scaleValueText.text = "Scale: " + scaleSlider.value.ToString("F2");
        }
    }

    // 当滑动条的值发生变化时，更新时间流速
    public void OnTimeSpeedChanged()
    {
        if (solarSystemController != null && timeSpeedSlider != null)
        {
            solarSystemController.daysPerFrame = timeSpeedSlider.value;  // 根据滑动条值调整daysPerFrame
            timeSpeedValueText.text = "Time Speed: " + timeSpeedSlider.value.ToString("F2");
        }
    }

    // 当滑动条的值发生变化时，更新视角缩放
    public void OnScaleChanged()
    {
        if (mainCamera != null && scaleSlider != null)
        {
            // 调整摄像机的缩放比例，使用fieldOfView控制透视摄像机缩放
            mainCamera.fieldOfView = defaultFieldOfView * scaleSlider.value;
            scaleValueText.text = "Scale: " + scaleSlider.value.ToString("F2");
        }
    }
}
