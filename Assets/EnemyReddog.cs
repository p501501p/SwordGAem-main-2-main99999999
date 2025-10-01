using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyReddog : Enemy
{
    public Transform groundCheck;
    public Transform wallCheck; 

    private bool detectGround;
    private bool detectWall; 

    public float speed = 1;
    public float radius = 0.2f;
    private int direction = -1;

    public LayerMask layerToCheck;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    { 
        // เคลื่อนที่ตาม direction
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);

        // ตรวจจับพื้น/กำแพง
        Flip();
    }

    private void Flip()
    {
        detectGround = Physics2D.OverlapCircle(groundCheck.position, radius, layerToCheck);
        detectWall   = Physics2D.OverlapCircle(wallCheck.position, radius, layerToCheck);

        
       if (!detectGround || detectWall)
        {
            direction *= -1;
            transform.localScale = new Vector3(-transform.localScale.x, 1, 1);
        }
    }

   private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, radius);
        Gizmos.DrawWireSphere(wallCheck.position, radius);
    } 
}
