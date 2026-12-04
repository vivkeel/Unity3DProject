using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("Fell off of map, restarting level");
            UIManager.addScore(-1000);
            ButtonManager.Continue();
        }
    }
}
