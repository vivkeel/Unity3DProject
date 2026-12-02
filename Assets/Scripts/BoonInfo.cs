using UnityEngine;

[CreateAssetMenu(fileName = "BoonInfo", menuName = "Scriptable Objects/BoonInfo")]
public class BoonInfo : ScriptableObject
{
    [Range(0f, 1f)]
    public float speedBuff;
    [Range(0f, 1f)]
    public float jumpBuff;
}
