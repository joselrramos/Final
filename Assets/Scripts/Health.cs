using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;

    [SerializeField] private HealthBarUI healthBar;


    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)){
            SetHealth(-20f);
        }
        if (Input.GetKeyDown(KeyCode.V)){
            SetHealth(20f);
        }

    }

    
    public void SetHealth(float healthChange)
    {
        currentHealth += healthChange;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        Debug.Log(currentHealth);
        healthBar.SetHealth(currentHealth);
        
        if(currentHealth <= 0)
        {
            SceneManager.LoadScene("GameOver");
            


        }


    }
}
