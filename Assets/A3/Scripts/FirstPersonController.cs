using System.Collections;
using UnityEngine;

/// <summary>
/// Controle em primeira pessoa: WASD anda, mouse olha, Shift corre, Espaço pula.
/// Também permite sentar (cadeira e pufe) e levantar.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    public static FirstPersonController Instance { get; private set; }

    public Transform cameraTransform;
    public float walkSpeed = 2.2f;        // m/s
    public float runSpeed = 4.0f;         // m/s
    public float jumpHeight = 0.6f;       // m
    public float gravity = -15f;          // m/s²
    public float mouseSensitivity = 2.0f;

    public bool IsSeated { get; private set; }

    CharacterController cc;
    float pitch, yaw, verticalVelocity;
    Vector3 standPosition;
    bool moving;

    void Awake()
    {
        Instance = this;
        cc = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
    }

    void Start() { LockCursor(true); }

    public static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    void Update()
    {
        // Esc solta o mouse (pausa); clique prende de novo
        bool locked = Cursor.lockState == CursorLockMode.Locked;
        if (InputCompat.Escape()) { LockCursor(!locked); return; }
        if (!locked) { if (InputCompat.Click()) LockCursor(true); return; }
        if (moving) return;

        // 1) olhar com o mouse: yaw gira o corpo, pitch inclina a câmera
        Vector2 look = InputCompat.Look() * mouseSensitivity;
        yaw += look.x;
        pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // 2) sentado: só olha; Espaço ou WASD levanta
        if (IsSeated)
        {
            if (InputCompat.Jump() || InputCompat.Move().sqrMagnitude > 0.5f) StandUp();
            return;
        }

        // 3) andar
        Vector2 input = InputCompat.Move();
        float speed = InputCompat.Run() ? runSpeed : walkSpeed;
        Vector3 move = (transform.right * input.x + transform.forward * input.y) * speed;

        // 4) gravidade e pulo (v = raiz de 2·g·h)
        if (cc.isGrounded)
        {
            verticalVelocity = -1f;
            if (InputCompat.Jump()) verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        // 5) move com colisão; × deltaTime = mesma velocidade em qualquer FPS
        cc.Move(move * Time.deltaTime);
    }

    public void SitDown(Vector3 eyePosition, Vector3 lookAt)
    {
        standPosition = transform.position;
        cc.enabled = false; // desliga a colisão enquanto está sentado
        Vector3 body = eyePosition - Vector3.up * cameraTransform.localPosition.y;
        Vector3 dir = lookAt - eyePosition;
        float targetYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        IsSeated = true;
        StartCoroutine(MoveTo(body, targetYaw));
    }

    public void StandUp()
    {
        StartCoroutine(MoveTo(standPosition, yaw));
        IsSeated = false;
    }

    // anima o corpo até a posição em 0,4 s (interpolação suave)
    IEnumerator MoveTo(Vector3 target, float targetYaw)
    {
        moving = true;
        Vector3 start = transform.position;
        float startYaw = yaw;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.4f)
        {
            float s = Mathf.SmoothStep(0, 1, t);
            transform.position = Vector3.Lerp(start, target, s);
            yaw = Mathf.LerpAngle(startYaw, targetYaw, s);
            pitch = Mathf.Lerp(pitch, 0f, s);
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0, 0);
            yield return null;
        }
        transform.position = target;
        cc.enabled = !IsSeated;
        moving = false;
    }
}
