using UnityEngine;

public class Attack : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Animator anim;
    [SerializeField] private Collider weaponCollider;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("SwordSwing");
        }
    }

    public void EnableWeaponCollder()
    {
        weaponCollider.enabled = true;
    }
    
    public void DisabledWeaponCollider()
    {
        weaponCollider.enabled = false;
    }
}
