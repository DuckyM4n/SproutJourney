using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float rotationSpeed = 10f;

    public float wallCheckDistance = 0.5f;
    public LayerMask obstacleMask;

    public Transform cam;
    public Animator animator;

    private Rigidbody rb;
    private Vector3 moveDir = Vector3.zero;
    private float currentSpd = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;
        rb.drag = 5f; 
    }

    void FixedUpdate()
    {
        if (moveDir.magnitude > 0.1f)
        {
            if (!Physics.Raycast(transform.position + Vector3.up * 0.1f, moveDir, wallCheckDistance, obstacleMask))
            {
                Vector3 newPos = rb.position + moveDir * moveSpeed * Time.fixedDeltaTime;
                rb.MovePosition(newPos);
                Quaternion targetRot = Quaternion.LookRotation(moveDir);
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
            }
        }
        else
        {
            rb.velocity = Vector3.zero;
            if (cam != null)
            {
                Vector3 lookDir = cam.transform.forward;
                lookDir.y = 0f;
                Quaternion targetRot = Quaternion.LookRotation(-lookDir);
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime));
            }
        }

        currentSpd = moveDir.magnitude;
        animator.SetFloat("Speed", currentSpd);
    }

    public void MoveUp(bool isPressed) => moveDir = isPressed ? Vector3.forward : Vector3.zero;
    public void MoveDown(bool isPressed) => moveDir = isPressed ? Vector3.back : Vector3.zero;
    public void MoveLeft(bool isPressed) => moveDir = isPressed ? Vector3.left : Vector3.zero;
    public void MoveRight(bool isPressed) => moveDir = isPressed ? Vector3.right : Vector3.zero;
}
