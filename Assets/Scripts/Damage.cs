using UnityEngine;

public class Damage : MonoBehaviour
{
    public float damage;
    public float Amount
    {
        get
        {
            return damage;
        }
        set
        {
            damage = Mathf.Max(value, 0);
        }
    }

    public string sourceTag;

    public void SetSourceTag(string tag)
    {
        sourceTag = tag;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(sourceTag))
        {
            return;
        }
        if (other.CompareTag("Enemy"))
        {

            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            enemy.SetEnemyHealth(damage);
        }
        if (other.CompareTag("Player"))
        {

            Health playerHealth = other.GetComponent<Health>();
            playerHealth.SetHealth(damage);
        }


    }
    
}
