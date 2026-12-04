using UnityEngine;

public class Coin : MonoBehaviour
{
    // coin goes spin :)
    public float spinSpeed = 1f;
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, spinSpeed));
    }

    // if player touches coin, coin disappears, score increases, and whatnot
    void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("Collected coin");
            PlayerPrefs.SetInt("coincount", PlayerPrefs.GetInt("coincount", 0) + 1);
            AudioManager.instance.Play("coin", transform);
            UIManager.addScore(100);
            Destroy(gameObject);
        }
    }
}
