using UnityEngine;

public class SpacePlayerController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float moveSpeed = 6f;
    public float turnSpeed = 10f;

    [Header("Fare & Kamera Ayarları")]
    public float mouseSensitivity = 0.25f;
    public float cameraDistance = 12f;
    public float minDistance = 5f;
    public float maxDistance = 30f;
    public float zoomSpeed = 2f;
    public float minPitch = -45f; // Gökyüzüne bakabilmek için
    public float maxPitch = 75f;

    private Camera mainCam;
    private Animator animator;
    private CharacterController controller;

    private float yaw = 0f;
    private float pitch = 15f;
    private Vector3 lastMousePos;

    private void Start()
    {
        mainCam = Camera.main;
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<CharacterController>();

        if (mainCam != null)
        {
            mainCam.fieldOfView = 65f; // Daha geniş ve ferah görüş açısı
            Vector3 angles = mainCam.transform.eulerAngles;
            yaw = angles.y;
            pitch = (angles.x > 180f) ? angles.x - 360f : angles.x;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleCameraInput();
    }

    private void LateUpdate()
    {
        UpdateCameraPosition();
    }

    private void HandleMovement()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 inputDir = new Vector3(h, 0f, v);
        bool isMoving = inputDir.magnitude > 0.1f;

        if (isMoving && mainCam != null)
        {
            Vector3 camForward = mainCam.transform.forward;
            Vector3 camRight = mainCam.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 moveDir = (camForward * v + camRight * h).normalized;

            if (controller != null)
                controller.Move(moveDir * moveSpeed * Time.deltaTime);
            else
                transform.position += moveDir * moveSpeed * Time.deltaTime;

            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetBool("isWalking", isMoving);
        }
    }

    private void HandleCameraInput()
    {
        // Sağ tık basılı tutulduğunda fare pozisyon farkıyla kamerayı döndür
        if (Input.GetMouseButtonDown(1))
        {
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButton(1))
        {
            Vector3 delta = Input.mousePosition - lastMousePos;
            lastMousePos = Input.mousePosition;

            yaw += delta.x * mouseSensitivity;
            pitch -= delta.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        // Fare tekerleği ile yakınlaş / uzaklaş
        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            cameraDistance -= scroll * zoomSpeed;
            cameraDistance = Mathf.Clamp(cameraDistance, minDistance, maxDistance);
        }
    }

    private void UpdateCameraPosition()
    {
        if (mainCam == null) return;

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 targetCenter = transform.position + Vector3.up * 1.5f;
        Vector3 offset = rotation * new Vector3(0f, 0f, -cameraDistance);

        mainCam.transform.position = targetCenter + offset;
        mainCam.transform.LookAt(targetCenter);
    }
}
