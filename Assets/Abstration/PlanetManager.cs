using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlanetManager : MonoBehaviour
{

    public static PlanetManager current;

    private void Awake()
    {
        if (current == null)
        {
            current = this;
        }
        else
        {
            Destroy(obj:this);
        }
    }


    [SerializeField]
    private UDateTime date;
    public event Action<DateTime> OnTimeChange;

    public UDateTime Date
    {
        get => date;
        set
        {
            date = value;
            TimeChanged(value.dateTime);  // activate when time changess
        }
    }

    public void TimeChanged(DateTime newTime)
    {
        // 当日期改变时，更新行星的位置或触发其他事件
        OnTimeChange?.Invoke(newTime);
        Debug.Log("Time changed to: " + newTime);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
