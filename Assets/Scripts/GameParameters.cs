using UnityEngine;

public static class GameParameters
{

    public static float PlayerSpeed = 5f;
    public static int PlayerMaxHealth = 10;
    public static int PlayerDamage = -1;

    public static float EnemyMinimumSpawnDelay = 1f;
    public static float EnemyMaximumSpawnDelay = 3f;

    public static float EnemyDetectRange = 5f;

    public static float EnemyAttackRange = 2f;
    public static int EnemyDamage = -1;
    public static int EnemyMaxHealth = 1;
    
    public static string EnemyAnimationIdle =  "IsIdle";
    public static string EnemyAnimationChasing = "IsChasing";
    public static string EnemyAnimationAttackingString = "IsAttacking";
    public static float EnemyMoveSpeed = 3f;
}
