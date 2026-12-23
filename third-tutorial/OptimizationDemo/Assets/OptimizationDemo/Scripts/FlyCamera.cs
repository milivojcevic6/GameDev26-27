using UnityEngine;
using UnityEngine.InputSystem;

// Tour mode (default): the camera follows a fixed route through all rooms,
// so Profiler numbers are comparable before and after a fix.
// Free mode (press T): WASD to move, Q/E down/up, hold right mouse to look, Shift for speed.
public class FlyCamera : MonoBehaviour
{
    public Vector3[] tour;
    public float tourSpeed = 5f;
    public float moveSpeed = 8f;
    public float lookSpeed = 0.15f;

    bool freeMode;
    int target;
    float yaw;
    float pitch;

    void Start()
    {
        SyncAngles();
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (kb != null && kb.tKey.wasPressedThisFrame)
        {
            freeMode = !freeMode;
            SyncAngles();
        }

        if (!freeMode && tour != null && tour.Length > 1)
        {
            Vector3 dest = tour[target];
            transform.position = Vector3.MoveTowards(transform.position, dest, tourSpeed * Time.deltaTime);

            Vector3 dir = dest - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 3f * Time.deltaTime);

            if ((transform.position - dest).sqrMagnitude < 0.04f)
                target = (target + 1) % tour.Length;
            return;
        }

        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 d = mouse.delta.ReadValue();
            yaw += d.x * lookSpeed;
            pitch = Mathf.Clamp(pitch - d.y * lookSpeed, -80f, 80f);
        }
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        if (kb == null) return;
        Vector3 move = Vector3.zero;
        if (kb.wKey.isPressed) move += Vector3.forward;
        if (kb.sKey.isPressed) move += Vector3.back;
        if (kb.aKey.isPressed) move += Vector3.left;
        if (kb.dKey.isPressed) move += Vector3.right;
        if (kb.eKey.isPressed) move += Vector3.up;
        if (kb.qKey.isPressed) move += Vector3.down;
        float speed = kb.leftShiftKey.isPressed ? moveSpeed * 3f : moveSpeed;
        transform.Translate(move * speed * Time.deltaTime, Space.Self);
    }

    void SyncAngles()
    {
        Vector3 e = transform.eulerAngles;
        yaw = e.y;
        pitch = e.x > 180f ? e.x - 360f : e.x;
    }
}
