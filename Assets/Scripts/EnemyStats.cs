using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyStat", menuName = "New Enemy stat")]
public class EnemyStats : ScriptableObject
{
    public enum states { idle, searching, chasing, attacking };
    public states currentState;
    public float sightRange;
    public float attackRange;
    public int maxHealth;
    public float walkPointRange;
    public LayerMask targetLayers;
    public LayerMask walkableLayers;
}
