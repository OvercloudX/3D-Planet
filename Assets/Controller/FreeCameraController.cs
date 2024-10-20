using UnityEngine;

public class FreeCameraController : MonoBehaviour
{
    public float moveSpeed = 10f;           // 摄像机移动速度
    public float rotationSpeed = 100f;      // 摄像机旋转速度
    public float zoomSpeed = 300f;           // 摄像机缩放速度
    public float minZoomDistance = 5f;      // 缩放最小距离
    public float maxZoomDistance = 100f;    // 缩放最大距离
    private float yaw = 0.0f;               // 用于水平旋转的角度
    private float pitch = 0.0f;             // 用于垂直旋转的角度

    void Update()
    {
        HandleMovement();   // 处理键盘移动
        HandleMouseRotation(); // 处理鼠标旋转
        HandleZoom();       // 处理鼠标滚轮缩放
    }

    // 处理键盘输入，控制摄像机的自由移动
    void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal");  // A/D 或 左/右箭头
        float moveZ = Input.GetAxis("Vertical");    // W/S 或 上/下箭头

        // 使用 Shift 键加快移动速度
        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            speed *= 2;
        }

        // 上下移动
        float moveY = 0;
        if (Input.GetKey(KeyCode.Space))  // 上升
        {
            moveY = 1;
        }
        else if (Input.GetKey(KeyCode.LeftControl))  // 下降
        {
            moveY = -1;
        }

        // 移动摄像机
        Vector3 move = transform.right * moveX + transform.up * moveY + transform.forward * moveZ;
        transform.position += move * speed * Time.deltaTime;
    }

    // 处理鼠标输入，控制摄像机旋转
    void HandleMouseRotation()
    {
        if (Input.GetMouseButton(1))  // 按住右键旋转摄像机
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed * Time.deltaTime;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed * Time.deltaTime;

            // 将旋转应用到摄像机上
            transform.eulerAngles = new Vector3(pitch, yaw, 0.0f);
        }
    }

    // 处理鼠标滚轮缩放视角
    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        Vector3 direction = transform.forward * scroll * zoomSpeed * Time.deltaTime;

        // 计算新的摄像机位置
        Vector3 newPosition = transform.position + direction;

        // 限制摄像机缩放的最小和最大距离
        float distanceFromOrigin = Vector3.Distance(newPosition, Vector3.zero);
        if (distanceFromOrigin >= minZoomDistance && distanceFromOrigin <= maxZoomDistance)
        {
            transform.position = newPosition; // 更新摄像机位置
        }
    }
}
