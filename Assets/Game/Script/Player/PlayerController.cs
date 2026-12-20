using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cam;
    public float speed = 1f;
    public float mouseSens = 0.1f;   // input baru lebih sensitif, jadi kecilkan
    public bool canMove = true;

    CharacterController cc;
    float pitch, yVel;
    const float gravity = -9.8f;
    Vector2 moveInput;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (!canMove || kb == null || mouse == null) { moveInput = Vector2.zero; return; }

        // Lihat
        Vector2 look = mouse.delta.ReadValue() * mouseSens;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Gerak (WASD)
        moveInput = Vector2.zero;
        if (kb.wKey.isPressed) moveInput.y += 1;
        if (kb.sKey.isPressed) moveInput.y -= 1;
        if (kb.dKey.isPressed) moveInput.x += 1;
        if (kb.aKey.isPressed) moveInput.x -= 1;

        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized * speed;

        yVel = cc.isGrounded ? -1f : yVel + gravity * Time.deltaTime;
        move.y = yVel;
        cc.Move(move * Time.deltaTime);
    }

    public bool IsMoving() => moveInput != Vector2.zero;
}