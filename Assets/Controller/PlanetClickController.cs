using UnityEngine;

public class PlanetClickController : MonoBehaviour
{
    public Camera mainCamera;                              // 主摄像机
    public float cameraFollowSpeed = 2.0f;                 // 摄像机跟随的速度
    private Transform targetPlanet;                        // 当前选中的行星
    private bool isFollowing = false;                      // 标记摄像机是否在跟随行星

    void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0))  // 0 表示左键点击
        {
            CheckPlanetClick();
        }

        // 检测是否按下 Escape 键来退出跟随模式
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            isFollowing = false;
            targetPlanet = null;
            Debug.Log("Exited Follow Mode by Escape.");
        }

        // 如果摄像机正在跟随行星
        if (isFollowing && targetPlanet != null)
        {
            FollowPlanet();
        }
    }


    // 检查用户点击的是否为行星
    void CheckPlanetClick()
    {
        // 通过摄像机射线检测点击
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            // 检查被点击的物体是否有行星标签
            if (hit.collider != null && hit.collider.CompareTag("Planet"))
            {
                // 如果点击的是行星，开始跟随该行星
                targetPlanet = hit.transform;  // 获取行星的 Transform
                isFollowing = true;
                Debug.Log("Selected Planet: " + targetPlanet.name);
            }
        }
        else
        {
            // 如果点击空白区域，取消跟随
            isFollowing = false;
            targetPlanet = null;
            Debug.Log("Exited Follow Mode.");
        }
    }


    // 摄像机跟随行星
    void FollowPlanet()
    {
        // 获取目标行星的位置
        Vector3 targetPosition = targetPlanet.position;

        // 定义一个摄像机的偏移距离，使摄像机保持在行星的前方或合理距离外
        float distanceFromPlanet = 2f; // distance from the planet
        Vector3 offset = new Vector3(0, 0, -distanceFromPlanet);

        // 平滑移动摄像机到行星前方的一个合理位置
        Vector3 desiredPosition = targetPlanet.position + targetPlanet.forward * -distanceFromPlanet;  // 可以根据需要调整这个偏移量
        Vector3 smoothedPosition = Vector3.Lerp(mainCamera.transform.position, desiredPosition, cameraFollowSpeed * Time.deltaTime);

        // 更新摄像机的位置，并确保行星始终在屏幕中央
        mainCamera.transform.position = smoothedPosition;
        mainCamera.transform.LookAt(targetPlanet);  // 始终保持摄像机朝向行星
    }

}
