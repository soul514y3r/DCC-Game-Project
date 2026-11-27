using UnityEngine;
using Unity.Properties;

[CreateAssetMenu(fileName = "PlayerObject", menuName = "Scriptable Objects/PlayerObject")]
public class PlayerObject : ScriptableObject
{
    [CreateProperty] public int HP;
    public string Name;
}
