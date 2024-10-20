using UnityEngine;
using UnityEngine.UI;
using System;

public class DateController : MonoBehaviour
{
    public Text dateText;                // 用于显示当前日期的 Text 组件
    public InputField dateInputField;    // 用于输入新日期的 InputField 组件
    public Button setDateButton;         // 设置日期的按钮
    public SolarSystemController solarSystemController;  // 引用 SolarSystemController

    void Start()
    {
        // 初始化时显示当前日期
        UpdateDateDisplay();

        // 为按钮添加点击事件监听
        setDateButton.onClick.AddListener(OnSetDateButtonClick);
    }

    // 更新 UI 上显示的当前日期
    void UpdateDateDisplay()
    {
        DateTime currentDate = solarSystemController.GetCurrentDate();  // 获取 SolarSystemController 中的当前日期
        dateText.text = "Current Date: " + currentDate.ToString("yyyy-MM-dd");
    }

    // 当点击 "Set Date" 按钮时调用
    void OnSetDateButtonClick()
    {
        string newDateString = dateInputField.text;  // 获取输入框中的日期字符串
        DateTime newDate;

        // 尝试解析用户输入的日期
        if (DateTime.TryParse(newDateString, out newDate))
        {
            // 如果解析成功，更新 SolarSystemController 中的日期
            solarSystemController.SetCurrentDate(newDate);

            // 更新 UI 上的日期显示
            UpdateDateDisplay();

            Debug.Log("New date set: " + newDate.ToString("yyyy-MM-dd"));
        }
        else
        {
            Debug.LogWarning("Invalid date format. Please enter a valid date (yyyy-MM-dd).");
        }

        // 清空输入框内容
        dateInputField.text = "";
    }
}
