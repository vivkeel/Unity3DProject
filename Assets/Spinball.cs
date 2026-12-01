using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]
public class Spinball : MonoBehaviour
{
    private Rigidbody rigidbody;
    private Vector2 inputVector;
    private bool moving;

    private Vector2 horizontalInput;
    [Range (0, 15)]
    public float moveScalar;
    [Range(0, 3000)]
    public float jumpScalar;
    [Range(0, 15)]
    public float deceleration;
    public Camera camera;
    // public bool grounded;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        inputVector = Vector2.zero;
        moving = false;
        // grounded = true;
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        if (moving) //&& grounded)
        {
            rigidbody.angularDamping = rigidbody.linearDamping = 0;
            rigidbody.AddForce(camera.transform.rotation * new Vector3(inputVector.x, 0, inputVector.y) * moveScalar);
        } else
        {
            rigidbody.angularDamping = rigidbody.linearDamping = 0;
        } 
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (context.action.WasPerformedThisDynamicUpdate())
        {
            moving = true;
            inputVector = context.ReadValue<Vector2>().normalized;
        } else if (context.action.WasReleasedThisDynamicUpdate())
        {
            moving = false; 
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        //if (!grounded) return;

        if (context.performed)
        {
            rigidbody.AddForce(jumpScalar * Vector3.up.normalized);
            //grounded = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            //if (GroundedCheck(collision)) grounded = true;
            if (!moving)
                rigidbody.angularDamping = rigidbody.linearDamping = deceleration;
        }
    }

    /*

    private bool GroundedCheck(Collision collision)
    {
        if (grounded) return true;

        if (collision.transform.tag == "Ground")
            if (collision.transform.position.y + collision.transform.localScale.y <= transform.position.y)
                return true;
     
        return false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            if (GroundedCheck(collision)) grounded = true;

            Debug.Log("touched ground");
        }
    }

    public bool isGrounded() { return grounded; }

    */
}
