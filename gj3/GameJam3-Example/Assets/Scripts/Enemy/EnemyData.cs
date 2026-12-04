using UnityEngine;

// =====================================================================
//  EnemyData  (rubric M3 - variants via ScriptableObjects)
// ---------------------------------------------------------------------
//  The prefab is the "HOW" (EnemyAI.cs), this asset is the "HOW MUCH".
//
//  Right-click in the Project window -> Create -> Horror -> Enemy Data.
//  We made two:
//    Stalker : slow, but sees far and searches for a long time
//    Runner  : fast, but short-sighted and gives up quickly
//  Both are dropped onto copies of the SAME Enemy prefab.
// =====================================================================
[CreateAssetMenu(menuName = "Horror/Enemy Data", fileName = "NewEnemyData")]
public class EnemyData : ScriptableObject
{
    public string displayName = "Enemy";

    [Header("Speeds (m/s)")]
    public float patrolSpeed = 1.2f;
    public float chaseSpeed = 3.5f;

    [Header("Senses")]
    public float sightRange = 10f;
    [Range(10f, 360f)] public float fieldOfView = 110f;   // degrees, like a cone in front of the eyes
    public float searchTime = 5f;                          // B1: how long it looks around before giving up

    [Header("Looks")]
    public Material bodyMaterial;
}
