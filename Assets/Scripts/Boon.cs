using UnityEngine;

public class Boon : MonoBehaviour
{
    public BoonInfo info;

    // making sure the boon has buff info. if not do random bullcrap
    void Start()
    {
        if (info == null)
        {
            info = new BoonInfo();
            info.speedBuff = Random.Range(0f, 1f);
            info.jumpBuff  = Random.Range(0f, 1f);
        }
    }

    // when player collects coin, apply buff to player and destroy the boon
    void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("Collected boon");
            PlayerPrefs.SetInt("booncount", PlayerPrefs.GetInt("booncount", 0) + 1);
            AudioManager.instance.Play("boon", transform);
            UIManager.addScore(250);

            collision.GetComponent<Spinball>().AddBoon(info);

            Destroy(gameObject);
        }
    }
}
