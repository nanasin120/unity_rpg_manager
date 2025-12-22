using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed; // 이동 속도
    private Vector2 moveInput; // 이동 입력받는거

    public Rigidbody2D theRB;
    public Animator animator;
    private Vector2 LastMoveInput;
    private SpriteRenderer spriteRenderer;
    private bool isMove;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // 기본 이동
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        moveInput.Normalize();

        if(moveInput != Vector2.zero) PlayerManager.instance.moveDirection = moveInput;

        theRB.velocity = moveInput * moveSpeed;

        //MoveAnimation();

        if (moveInput != Vector2.zero && !isMove)
        {
            isMove = true;
        }
        else if (moveInput == Vector2.zero)
        {
            
        }
    }

    public void stopMoving()
    {
        moveInput = Vector2.zero;
        LastMoveInput = Vector2.zero;
        animator.SetBool("isMove", false);
        isMove = false;
    }
    
    void MoveAnimation(){
        if (moveInput != Vector2.zero)
        {
            animator.SetBool("isMove", true);
            LastMoveInput = moveInput;

            if (moveInput.x < 0)
            { // 왼쪽 이동
                spriteRenderer.flipX = true;

                animator.SetFloat("MoveX", -moveInput.x);
                animator.SetFloat("MoveY", moveInput.y);
            }
            else if (moveInput.x >= 0)
            { // 오른쪽 이동
                spriteRenderer.flipX = false;

                animator.SetFloat("MoveX", moveInput.x);
                animator.SetFloat("MoveY", moveInput.y);
            }
            
        }
        else{
            animator.SetBool("isMove", false);
            isMove = false;

            if (LastMoveInput.x < 0)
            {
                spriteRenderer.flipX = true;
                animator.SetFloat("MoveX", -LastMoveInput.x);
                animator.SetFloat("MoveY", LastMoveInput.y);
            }
            else
            {
                spriteRenderer.flipX = false;
                animator.SetFloat("MoveX", LastMoveInput.x);
                animator.SetFloat("MoveY", LastMoveInput.y);
            }

        }
    }
}
