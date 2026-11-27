using UnityEngine;
using Unity.Properties;

[CreateAssetMenu(fileName = "EnemyObject", menuName = "Scriptable Objects/EnemyObject")]
public class EnemyObject : ScriptableObject
{
    [CreateProperty] public string Name;
    public int HP;
    [CreateProperty] public string Health => ("HP: "+HP);
}
