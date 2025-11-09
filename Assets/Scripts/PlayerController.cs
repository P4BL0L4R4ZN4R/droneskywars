using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // Velocidad del jugador
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Leer input (WASD o flechas)
        movement.x = Input.GetAxisRaw("Horizontal"); // A/D o flechas ←→
        movement.y = Input.GetAxisRaw("Vertical");   // W/S o flechas ↑↓

        // Actualizar animación si existe un parámetro "isMoving"
        bool isMoving = movement.x != 0 || movement.y != 0;
        anim.SetBool("isMoving", isMoving);
    }

    void FixedUpdate()
    {
        // Mover el jugador
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
