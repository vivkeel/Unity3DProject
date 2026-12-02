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
        Debug.Log("Collected coin");
        PlayerPrefs.SetInt("coincount", PlayerPrefs.GetInt("booncount", 0) + 1);
        Destroy(gameObject);
    }
}
