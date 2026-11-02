using UnityEngine;
using UnityEngine.InputSystem;

public class Move : MonoBehaviour
{
    CharacterController controller;

    float horizontalInput;
    float verticalInput;
    [Range (1, 15)]
    public int moveScalar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        controller.Move(new Vector3(horizontalInput, 0, verticalInput) * moveScalar);   
    }
}
