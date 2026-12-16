using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private int maximumHealth;
    private int currentHealth;
    public UI UI;
    void Start()
    {
        maximumHealth = GameParameters.PlayerMaxHealth;
        currentHealth = maximumHealth;
        UI.ShowHealth(currentHealth, maximumHealth);
    }

    public void ChangeHealth(int amount)
    {
        currentHealth = currentHealth + amount;
        if (currentHealth > maximumHealth)
        {
            currentHealth = maximumHealth;
        }

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }
        UI.ShowHealth(currentHealth, maximumHealth);
    }

    
}
