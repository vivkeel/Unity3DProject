using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public GameObject pov;
    public float easing = 1.0f;
    private Vector3 originalPosition;
    private Quaternion originalAngle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalPosition = transform.position;
        originalAngle = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        // ease to target (player)
        Vector3 newPosition = pov.transform.position + originalPosition;
        Vector3 translate = newPosition - transform.position;
        translate *= easing;
        translate *= Time.deltaTime;
        transform.position += translate;
    }

    public void look(float lookSpeed, Vector2 lookInput)
    {
        transform.rotation.SetLookRotation(lookInput * Time.deltaTime * lookSpeed);
    }
}
