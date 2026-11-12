using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Game/Player Stats")]
public class PlayerStats : ScriptableObject
{
    public float moveSpeed;
    public float jumpForce;
    public float groundCheckRadius;
    public int maxHearts;
    public float fallY;
    public float invincibilityTime;
    public float blinkInterval;
    public int hazardDamage;
    public int attackDamage = 1;
    public float attackCooldown = .4f;
    public float projectileSpeed = 8f;
    public float projectileLifetime = 2f;
    public float projectileScale = .28f;
}
