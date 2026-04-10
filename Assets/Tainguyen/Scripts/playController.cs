using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playController : MonoBehaviour
{
    public float moveSpeed = 4f;
    public Rigidbody2D rb2b;
    public Animator playerAnimatoins;
    public Transform diemXuatPhat;
    Vector2 moveInput;

    void Start()
    {
        if (rb2b == null) rb2b = GetComponent<Rigidbody2D>();
        if (playerAnimatoins == null) playerAnimatoins = GetComponent<Animator>();
        if (diemXuatPhat != null)
        {
            transform.position = diemXuatPhat.position;
        }
    }

    void Update()
    {
     
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        moveInput.Normalize();

   
        rb2b.velocity = moveInput * moveSpeed;
        if (moveInput != Vector2.zero)
        {
     
            playerAnimatoins.SetFloat("Horizontal", moveInput.x);
            playerAnimatoins.SetFloat("Vertical", moveInput.y);
            playerAnimatoins.SetBool("IsMoving", true);
        }
        else
        {
           
            playerAnimatoins.SetBool("IsMoving", false);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
          
            if (playerAnimatoins != null)
            {
                playerAnimatoins.SetTrigger("Pickup");
            }

        
        }
    } 

}