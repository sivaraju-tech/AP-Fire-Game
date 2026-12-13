using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public VirtualJoystick joystick;
    public TouchLook look;
    public Transform cameraPivot;
    public float moveSpeed = 5f;
    public float lookSensitivity = 0.15f;
    public float gravity = -20f;
    public Weapon weapon;

    CharacterController cc;
    float pitch, vy;

    void Awake() { cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (look != null) ApplyLook(look.Delta);

        Vector2 m = joystick ? joystick.Value : Vector2.zero;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (!Application.isMobilePlatform)
        {
            m = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetMouseButton(1))
                ApplyLook(new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 10f);
            if (Input.GetKeyDown(KeyCode.R) && weapon) weapon.Reload();
            if (Input.GetMouseButton(0) && weapon) weapon.Fire();
        }
#endif
        Vector3 move = (transform.right * m.x + transform.forward * m.y) * moveSpeed;
        if (cc.isGrounded && vy < 0) vy = -2f;
        vy += gravity * Time.deltaTime;
        move.y = vy;
        cc.Move(move * Time.deltaTime);
    }

    void ApplyLook(Vector2 delta)
    {
        transform.Rotate(0, delta.x * lookSensitivity, 0);
        pitch = Mathf.Clamp(pitch - delta.y * lookSensitivity, -35f, 60f);
        if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);
    }
}
