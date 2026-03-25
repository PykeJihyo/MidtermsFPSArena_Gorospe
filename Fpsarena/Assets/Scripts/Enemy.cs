using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health = 100;
    public Animator animator;

    Rigidbody[] ragdollBodies;
    bool isDead = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        SetRagdoll(false);

        if (GameManager.instance != null)
            GameManager.instance.RegisterEnemy();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        animator.SetTrigger("Death");

        Invoke(nameof(EnableRagdoll), 1.2f);
    }

    void EnableRagdoll()
    {
        if (animator != null)
            animator.enabled = false;

        SetRagdoll(true);

        if (GameManager.instance != null)
            GameManager.instance.EnemyDied();
    }

    void SetRagdoll(bool state)
    {
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = !state;
        }
    }
}
