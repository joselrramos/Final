using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    public float maxHealth;
    public float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;


    }
    
    public void SetEnemyHealth(float healthChange)
    {
        currentHealth += healthChange;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        Debug.Log(currentHealth);
        
        if(currentHealth <= 0)
        {
            Destroy(gameObject);
        }


    }
}
