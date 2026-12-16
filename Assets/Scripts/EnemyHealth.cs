using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public EnemyDrop EnemyDrop;
    private int maximumHealth;
    private int currentHealth;
    void Start()
    {
        maximumHealth = GameParameters.EnemyMaxHealth;
        currentHealth = maximumHealth;
    }
    public void ChangeHealth(int amount)
    {
        currentHealth = currentHealth + amount;
        print("enemy health: " + currentHealth);
        if (currentHealth > maximumHealth)
        {
            currentHealth = maximumHealth;
        }

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        if (currentHealth == 0)
        {
            EnemyDrop.SpawnTileOnEnemyDeath();
            Destroy(gameObject);
        }
    }

    
}
