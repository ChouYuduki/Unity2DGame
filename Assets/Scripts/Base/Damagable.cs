using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Damagable : MonoBehaviour
{
    [System.Serializable]
    public class DamageableEvent: UnityEvent<Damager, Damagable> { }
    public DamageableEvent onTakeDamage;
    public DamageableEvent onDie;

    [Header("Health")]
    public float maxHealth;
    public float currentHealth { get; set; }

    public void TakeDamage(Damager damager)
    {
        currentHealth -= damager.damage;
        onTakeDamage.Invoke(damager, this);
        if(currentHealth <= 0)
        {
            // die
            onDie.Invoke(damager, this);
            
        }
    }

}
