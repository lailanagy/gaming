using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playercontrol : MonoBehaviour
{
    public float moveSpeed;
    public float jumphHeight;
    public keyCode spacebar;
    public keycode L;
    public keycode R;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(spacebar))
        {
            jump();
        }
          if (Input.GetKey(L))
        {
           GetComponent<Rigidbody2D>().velocity = new vector2(-moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
        }
        if (Input.GetKey(R))
        {
           GetComponent<Rigidbody2D>().velocity = new vector2(moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
        }
    }
    void jump()
    {
 GetComponent<Rigidbody2D>().velocity = new vector2( GetComponent<Rigidbody2D>().velocity.x,jumphHeight);
        }
    }
    if (Input.GetKey(L))
    {
        GetComponent<Rigidbody2D>().velocity = new vector2(-moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
        }
    if (GetComponent<spriteRender>()!=null)
    {
        GetComponent<spriteRender>().flipX=true;
        }
          if (Input.GetKey(R))
    {
        GetComponent<Rigidbody2D>().velocity = new vector2(moveSpeed, GetComponent<Rigidbody2D>().velocity.y);
        }
    if (GetComponent<spriteRender>()!=null)
    {
        GetComponent<spriteRender>().flipX=false;
        }
        public Transform groundCheck;
        public float groundCheckRadius;
        public LayerMask whatIsGround;
        private bool grounded;
        
        void FixedUpdate(){
            grounded=Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,whatIsGround);
        }
        void Update(){
            if (Input.GetKeyDown(spacebar)&& grounded){
                jump();
            }
            if (Input.GetKey(L)){
                GetComponent<Rigidbody2D>().velocity= new vector2(-moveSpeed,GetComponent<Rigidbody2D>().velocity.y);

    if (GetComponent<spriteRender>()!=null)
    {
        GetComponent<spriteRender>().flipX=true;
        }
            
             if (Input.GetKey(R)){
                GetComponent<Rigidbody2D>().velocity= new vector2(-moveSpeed,GetComponent<Rigidbody2D>().velocity.y);

    if (GetComponent<spriteRender>()!=null)
    {
        GetComponent<spriteRender>().flipX=false;
        }
            
             }       
}
