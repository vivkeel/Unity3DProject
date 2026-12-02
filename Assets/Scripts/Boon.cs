using UnityEngine;

public class Boon : MonoBehaviour
{
    public BoonInfo info;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (info == null)
        {
            info = new BoonInfo();
            info.speedBuff = Random.Range(0f, 1f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider collision)
    {
        if (collision.transform.tag == "Player")
        {
            Debug.Log("Collected boon");
            PlayerPrefs.SetInt("booncount", PlayerPrefs.GetInt("booncount", 0) + 1);
            AudioManager.instance.Play("boon", transform);

            collision.GetComponent<Spinball>().AddBoon(info);

            Destroy(gameObject);
        }
    }
}
