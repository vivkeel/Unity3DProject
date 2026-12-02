using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class Spinball : MonoBehaviour
{
    private Rigidbody rigidbody;
    private Vector2 inputVector;
    private bool moving;
    private bool looking;

    private Vector2 horizontalInput;
    private Vector2 lookInput;
    public float moveScalar;
    public float jumpScalar;
    private float actualMoveSpeed;
    private float actualJumpHeight;
    [Range(0, 15)]
    public float deceleration;
    public CameraFollow camera;
    [Range(0f, 100f)]
    public float cameraSpeed;
    private bool canJump;
    private bool canPlayLandSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        inputVector = Vector2.zero;
        moving = looking = false;
        canJump = canPlayLandSFX = true;

        actualMoveSpeed = PlayerPrefs.GetFloat("moveSpeed", moveScalar);
        actualJumpHeight = PlayerPrefs.GetFloat("jumpHeight", jumpScalar);
    }

    // Update is called once per frame
    void Update()
    {
        if (looking)
            camera.look(cameraSpeed, lookInput);
    }

    void FixedUpdate()
    {
        if (moving) //&& grounded)
        {
            rigidbody.angularDamping = rigidbody.linearDamping = 0;
            rigidbody.AddForce(camera.transform.rotation * new Vector3(inputVector.x, 0, inputVector.y) * actualMoveSpeed);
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
            inputVector = Vector2.zero;
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (!canJump) return;

        if (context.performed)
        {
            rigidbody.AddForce(actualJumpHeight * Vector3.up.normalized);
            canJump = false;
            AudioManager.instance.Play("jump", transform);
        }
    }

    public void Look(InputAction.CallbackContext context)
    {
        if (context.action.WasPerformedThisDynamicUpdate())
        {
            looking = true;
            lookInput = context.ReadValue<Vector2>().normalized;
        }
        else if (context.action.WasReleasedThisDynamicUpdate())
        {
            looking = false;
            lookInput = Vector3.zero;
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

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            if (!canJump) canJump = true;
            if (canPlayLandSFX) AudioManager.instance.Play("land", transform);
            StartCoroutine(LandSFXCooldown());
            Debug.Log("touched ground");
        }
    }

    public bool ableToJump() { return canJump; }

    public void AddBoon(BoonInfo boon)
    {
        actualMoveSpeed *= (1 + boon.speedBuff);
        actualJumpHeight *= (1 + boon.jumpBuff);

        PlayerPrefs.SetFloat("moveSpeed", actualMoveSpeed);
        PlayerPrefs.SetFloat("jumpHeight", actualJumpHeight);
    }

    public float getTotalSpeedBuff ()
    {
        return (actualMoveSpeed / moveScalar) - 1f;
    }

    public float getTotalJumpBuff()
    {
        return (actualJumpHeight / jumpScalar) - 1f;
    }

    private IEnumerator LandSFXCooldown()
    {
        canPlayLandSFX = false;
        yield return new WaitForSeconds(1f);
        canPlayLandSFX = true;
    }
}
