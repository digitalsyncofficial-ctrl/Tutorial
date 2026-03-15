using UnityEngine;

/// <summary>
/// Скрипт управления персонажем для Top Down игры.
/// Поддерживает движение, анимации "Idle" и "Run", а также отражение модели по горизонтали.
/// </summary>

[RequireComponent(typeof(Rigidbody2D))]

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Components")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;

    [Header("Test Flip")]
    [SerializeField] public GameObject graphics;


    private Vector2 movement;

    private void Reset()
    {
        // Автоматически подтягиваем компоненты, если они есть на объекте
        rb = GetComponent<Rigidbody2D>();
        animator = graphics.GetComponent<Animator>();
    }


    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D или стрелки
        movement.y = Input.GetAxisRaw("Vertical");   // W/S или стрелки

        // Нормализуем вектор, чтобы движение по диагонали не было быстрее
        movement = movement.normalized;

        // Управление анимацией
        HandleAnimation();
    }

    private void FixedUpdate()
    {
        // Двигаем персонажа с использованием Rigidbody2D
        rb.linearVelocity = movement * moveSpeed;
    }

    private void HandleAnimation()
    {
        // Если персонаж двигается — проигрываем "Run", иначе "Idle"
        bool isMoving = movement.sqrMagnitude > 0;
        animator.SetBool("isRunning", isMoving);

        // Отражение спрайта при движении влево/вправо
        if (movement.x != 0)
        {
            Vector3 scale = graphics.transform.localScale;
            scale.x = Mathf.Sign(movement.x) * Mathf.Abs(scale.x);
            graphics.transform.localScale = scale;
        }
    }
}
