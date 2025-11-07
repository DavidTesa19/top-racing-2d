using UnityEngine;
using System.Collections;
using Unity.Mathematics;

public class CharacterController : MonoBehaviour
{
    public float movementSpeed;

    public float animationSpeed;

    public Animator playerAnimator;

    public bool isMoving;

    public float inputX, inputY;

    public Vector2 actualSpeedVector;

    public Rigidbody2D rb;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetInput();

        ApplyMovement();

        ApplyAnimation();
    }

    void GetInput()
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1)
            input = input.normalized;

        inputX = input.x;
        inputY = input.y;
    }

    void ApplyMovement()
    {
        actualSpeedVector = new Vector2(inputX, inputY) * movementSpeed;

        rb.linearVelocity = actualSpeedVector;

        if (actualSpeedVector.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(actualSpeedVector.y, actualSpeedVector.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle); // Adjust -90 if sprite faces a different direction by default
        }
    }

    void ApplyAnimation()
    {
        if (rb.linearVelocity.magnitude != 0)
        {
            playerAnimator.SetBool("isWalking", true);
        }
        else
        {
            playerAnimator.SetBool("isWalking", false);
        }
    }
}
