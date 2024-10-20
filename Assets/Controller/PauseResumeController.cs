using UnityEngine;
using UnityEngine.UI;

public class TimeController : MonoBehaviour
{
    public Button pauseResumeButton;          // UI按钮用于控制暂停和恢复
    public SolarSystemController solarSystemController; // 引用SolarSystemController

    private bool isPaused = false;            // 标记当前是否处于暂停状态
    private float savedDaysPerFrame;          // 用于存储恢复时间时的daysPerFrame值

    void Start()
    {
        // 监听按钮点击事件
        pauseResumeButton.onClick.AddListener(PauseOrResumeTime);
        UpdateButtonText();  // 初始化按钮文本
    }

    // 切换暂停与恢复
    void PauseOrResumeTime()
    {
        if (isPaused)
        {
            ResumeTime();    // 如果当前是暂停状态，恢复时间
        }
        else
        {
            PauseTime();     // 如果当前是运行状态，暂停时间
        }
    }

    // 暂停时间
    void PauseTime()
    {
        // 保存当前的daysPerFrame
        savedDaysPerFrame = solarSystemController.daysPerFrame;

        // 将daysPerFrame设置为0，停止所有的时间推进
        solarSystemController.daysPerFrame = 0;

        isPaused = true;  // 更新暂停状态
        UpdateButtonText();  // 更新按钮文本
    }

    // 恢复时间
    void ResumeTime()
    {
        // 恢复之前保存的daysPerFrame
        solarSystemController.daysPerFrame = savedDaysPerFrame;

        isPaused = false;  // 更新暂停状态
        UpdateButtonText();  // 更新按钮文本
    }

    // 更新按钮文本
    void UpdateButtonText()
    {
        pauseResumeButton.GetComponentInChildren<Text>().text = isPaused ? "Resume" : "Pause";
    }
}

