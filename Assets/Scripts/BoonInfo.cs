using UnityEngine;

[CreateAssetMenu(fileName = "BoonInfo", menuName = "Scriptable Objects/BoonInfo")]
public class BoonInfo : ScriptableObject
{
    // two numbers that represent a precentage to be added to the respective value
    [Range(0f, 1f)]
    public float speedBuff;
    [Range(0f, 1f)]
    public float jumpBuff;
}
