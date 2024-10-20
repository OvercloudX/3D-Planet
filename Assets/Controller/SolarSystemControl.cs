using System;
using System.Collections.Generic;
using UnityEngine;

public class SolarSystemController : MonoBehaviour
{
    public PlanetManager planetManager;
    public float daysPerFrame = 0.1f;  // 每帧时间步长天数
    private Dictionary<PlanetData.Planet, GameObject> planetGameObjects;
    private Dictionary<PlanetData.Planet, float> planetRotationSpeeds;
    private Dictionary<PlanetData.Planet, OrbitRenderer> planetOrbits;

    public DateTime currentDate;  // 添加类成员变量，用于存储当前日期

    public GameObject mercury;
    public GameObject venus;
    public GameObject earth;
    public GameObject mars;
    public GameObject jupiter;
    public GameObject saturn;
    public GameObject uranus;
    public GameObject neptune;

    public OrbitRenderer mercuryOrbit;
    public OrbitRenderer venusOrbit;
    public OrbitRenderer earthOrbit;
    public OrbitRenderer marsOrbit;
    public OrbitRenderer jupiterOrbit;
    public OrbitRenderer saturnOrbit;
    public OrbitRenderer uranusOrbit;
    public OrbitRenderer neptuneOrbit;

    void Start()
    {
        // 初始化当前日期为系统当前时间
        currentDate = DateTime.Now;

        planetGameObjects = new Dictionary<PlanetData.Planet, GameObject>
        {
            { PlanetData.Planet.Mercury, mercury },
            { PlanetData.Planet.Venus, venus },
            { PlanetData.Planet.Earth, earth },
            { PlanetData.Planet.Mars, mars },
            { PlanetData.Planet.Jupiter, jupiter },
            { PlanetData.Planet.Saturn, saturn },
            { PlanetData.Planet.Uranus, uranus },
            { PlanetData.Planet.Neptune, neptune }
        };

        planetRotationSpeeds = new Dictionary<PlanetData.Planet, float>
        {
            { PlanetData.Planet.Mercury, 6.14f },
            { PlanetData.Planet.Venus, -1.48f },
            { PlanetData.Planet.Earth, 360f },
            { PlanetData.Planet.Mars, 350.89f },
            { PlanetData.Planet.Jupiter, 870.5f },
            { PlanetData.Planet.Saturn, 810.79f },
            { PlanetData.Planet.Uranus, -501.16f },
            { PlanetData.Planet.Neptune, 536.31f }
        };

        planetOrbits = new Dictionary<PlanetData.Planet, OrbitRenderer>
        {
            { PlanetData.Planet.Mercury, mercuryOrbit },
            { PlanetData.Planet.Venus, venusOrbit },
            { PlanetData.Planet.Earth, earthOrbit },
            { PlanetData.Planet.Mars, marsOrbit },
            { PlanetData.Planet.Jupiter, jupiterOrbit },
            { PlanetData.Planet.Saturn, saturnOrbit },
            { PlanetData.Planet.Uranus, uranusOrbit },
            { PlanetData.Planet.Neptune, neptuneOrbit }
        };

        PlanetManager.current.OnTimeChange += UpdatePosition;
    }

    void Update()
    {
        // 每帧增加时间
        currentDate = currentDate.AddDays(daysPerFrame);

        // 更新 PlanetManager 的时间
        planetManager.Date = new UDateTime { dateTime = currentDate };

        // 更新行星位置
        UpdatePosition(currentDate);

        // 更新每个行星的自转
        RotatePlanets(daysPerFrame);
    }

    // 允许外部脚本获取当前日期
    public DateTime GetCurrentDate()
    {
        return currentDate;
    }

    // 允许外部脚本设置当前日期
    public void SetCurrentDate(DateTime newDate)
    {
        currentDate = newDate;
        planetManager.Date = new UDateTime { dateTime = currentDate };
        UpdatePosition(currentDate);
    }

    void UpdatePosition(DateTime t)
    {
        foreach (PlanetData.Planet planet in Enum.GetValues(typeof(PlanetData.Planet)))
        {
            Vector3 position = PlanetData.GetPlanetPosition(planet, t);
            if (planetGameObjects.ContainsKey(planet))
            {
                planetGameObjects[planet].transform.position = position;

                if (planetOrbits.ContainsKey(planet))
                {
                    planetOrbits[planet].AddPosition(position);
                }
            }
        }
    }

    void RotatePlanets(float daysPerFrame)
    {
        foreach (PlanetData.Planet planet in Enum.GetValues(typeof(PlanetData.Planet)))
        {
            if (planetGameObjects.ContainsKey(planet))
            {
                float rotationSpeed = 360f * (daysPerFrame / (360.0f / planetRotationSpeeds[planet]));
                planetGameObjects[planet].transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
        }
    }
}

