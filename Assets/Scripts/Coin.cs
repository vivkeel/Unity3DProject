using UnityEngine;

public class Coin : MonoBehaviour
{
    public float spinSpeed = 1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 0, spinSpeed));
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("Collected coin");
            PlayerPrefs.SetInt("coincount", PlayerPrefs.GetInt("coincount", 0) + 1);
            AudioManager.instance.Play("coin", transform);
            Destroy(gameObject);
        }
    }
}
