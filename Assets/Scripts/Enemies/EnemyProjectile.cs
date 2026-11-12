using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    int damage;
    LayerMask walls;
    Camera view;
    bool playerShot;

    public void Launch(Vector2 velocity, float lifetime, int amount, LayerMask obstacles, Camera camera)
    {
        damage = amount;
        walls = obstacles;
        view = camera;
        GetComponent<Rigidbody2D>().linearVelocity = velocity;
        Destroy(gameObject, lifetime);
    }

    public void LaunchPlayerShot(Vector2 velocity, float lifetime, int amount, LayerMask obstacles, Camera camera)
    {
        playerShot = true;
        Launch(velocity, lifetime, amount, obstacles, camera);
    }

    void Update()
    {
        if (!EnemyBrain.Visible(view, transform.position)) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (playerShot)
        {
            Boss boss = other.GetComponentInParent<Boss>();
            if (boss)
            {
                if (EnemyBrain.Visible(view, boss.transform.position))
                    boss.TakeHit(damage, transform.position);
                Destroy(gameObject);
            }
            else if ((walls.value & (1 << other.gameObject.layer)) != 0)
                Destroy(gameObject);

            return;
        }

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            if (EnemyBrain.Visible(view, health.transform.position)) health.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if ((walls.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
        }
    }
}
