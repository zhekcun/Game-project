using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 15f;
    [SerializeField] private float deceleration = 20f;

    private InputSystem_Actions controls;
    private Vector2 moveInput;
    private Vector2 currentVelocity;
    private Vector2 smoothedVelocity;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void OnDisable()
    {
        controls.Player.Disable();
    }

    void Update()
    {
        // Читаем ввод из стандартного действия Move
        moveInput = controls.Player.Move.ReadValue<Vector2>();

        // Нормализация вектора движения
        if (moveInput.magnitude > 1f)
            moveInput.Normalize();

        // Плавное изменение скорости
        Vector2 targetVelocity = moveInput * moveSpeed;
        currentVelocity = Vector2.MoveTowards(
            currentVelocity,
            targetVelocity,
            (targetVelocity.magnitude > 0.01f ? acceleration : deceleration) * Time.deltaTime
        );

        // Применяем движение напрямую к позиции
        transform.position += (Vector3)currentVelocity * Time.deltaTime;
    }
    void OnDrawGizmos()
    {
        // Рисуем направление движения
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)currentVelocity * 0.5f);

        // Рисуем вектор ввода
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)moveInput * 0.3f);
    }
}
