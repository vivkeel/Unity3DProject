using UnityEngine;

public class Goalpost : MonoBehaviour
{
    void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Player")
        {
            AudioManager.instance.Play("win", transform);
            UIManager.addScore(2000);
            ButtonManager.EndGame();
        }
    }
}
