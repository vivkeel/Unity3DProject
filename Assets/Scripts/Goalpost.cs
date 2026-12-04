using UnityEngine;

// an object that when touched, the player has won and displays a win screen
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
