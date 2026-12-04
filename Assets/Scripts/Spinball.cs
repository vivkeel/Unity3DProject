using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using System.Collections;
using Unity.Cinemachine;

[RequireComponent(typeof(Rigidbody))]
public class Spinball : MonoBehaviour
{
    private Rigidbody rigidbody;

    // input values
    private bool moving;
    private Vector2 inputVector;
    
    // move scalars
    public float moveScalar;
    public float jumpScalar;

    // buffed move scalars (from boons)
    private float actualMoveSpeed;
    private float actualJumpHeight;

    // slowing down player when not inputting
    [Range(0, 15)]
    public float deceleration;

    // bools
    private bool canJump; // if player hasnt jumped and has landed, player Can Jump (hence the name)
    private bool canPlayLandSFX; // if true, plays sfx and adds particles when player lands

    // instantiates particles when landing (has a cooldown)
    public GameObject smokeCloudParticles;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // initalizations
        rigidbody = GetComponent<Rigidbody>();
        inputVector = Vector2.zero;
        moving = false;
        canJump = canPlayLandSFX = true;

        // retrieving player prefs (if possible)
        if (PlayerPrefs.GetFloat("moveSpeed", moveScalar) != 0)
            actualMoveSpeed = PlayerPrefs.GetFloat("moveSpeed", moveScalar);
        else
            actualMoveSpeed = moveScalar;

        if (PlayerPrefs.GetFloat("jumpHeight", jumpScalar) != 0)
            actualJumpHeight = PlayerPrefs.GetFloat("jumpHeight", jumpScalar);
        else
            actualJumpHeight = jumpScalar;
    }

    // move every fixed frame via movement vector given by move()
    void FixedUpdate()
    {
        if (moving) 
        {
            rigidbody.AddForce(new Vector3(inputVector.x, 0, inputVector.y) * actualMoveSpeed);
        } 
    }

    // move input action
    // doesnt actually perform movement, sets movement vector to read value to apply in fixedupdate()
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

    // jump input action
    public void Jump(InputAction.CallbackContext context)
    {
        if (!canJump) return; // hasnt consumed jump yet

        if (context.performed)
        {
            rigidbody.AddForce(actualJumpHeight * Vector3.up.normalized);
            canJump = false;
            AudioManager.instance.Play("jump", transform);
        }
    }

    // when player lands on ground, the player is able to jump again. also, regardless of previous jumps, plays landing particles and sfx
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            if (!canJump) canJump = true;
            if (canPlayLandSFX) { 
                AudioManager.instance.Play("land", transform);
                if (smokeCloudParticles != null) Instantiate(smokeCloudParticles, transform.position, Quaternion.identity);
                StartCoroutine(LandSFXCooldown());
            }
            Debug.Log("touched ground");
        }
    }

    // apply kinetic friction to player
    private void OnCollisionStay(Collision collision)
    {
        if (collision.transform.tag == "Ground")
        {
            if (!moving)
                rigidbody.angularDamping = rigidbody.linearDamping = deceleration;
        }
    }


    // adding buff to player and updates player pref
    public void AddBoon(BoonInfo boon)
    {
        actualMoveSpeed += (moveScalar * boon.speedBuff);
        actualJumpHeight += (jumpScalar * boon.jumpBuff);

        PlayerPrefs.SetFloat("moveSpeed", actualMoveSpeed);
        PlayerPrefs.SetFloat("jumpHeight", actualJumpHeight);
    }

    // either function returns buff amount as a ratio to original amount minus one

    public float getTotalSpeedBuff ()
    {
        return (actualMoveSpeed / moveScalar) - 1f;
    }

    public float getTotalJumpBuff()
    {
        return (actualJumpHeight / jumpScalar) - 1f;
    }

    // land sound effect and particle cooldown 
    private IEnumerator LandSFXCooldown()
    {
        canPlayLandSFX = false;
        yield return new WaitForSeconds(1f);
        canPlayLandSFX = true;
    }
}
