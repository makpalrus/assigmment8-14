using System.Collections;
using UnityEngine;

public class Boss : EnemyBrain
{
    enum State { Idle, Aim, Cooldown, Dead }
    State state;
    public int HP { get; private set; }
    [SerializeField] EnemyProjectile projectilePrefab;
    JuiceEffects juice;

    protected override void Start()
    {
        base.Start();
        if (!enabled) return;

        HP = stats.maxHP;
        juice = ui.juice;
        SetState(State.Idle);
    }

    void SetState(State next)
    {
        state = next;
        timer = 0f;
        picture.color = normalColor;

        string hint = "GET READY";
        if (next == State.Aim)
        {
            Warn();
            GameAudio.Instance.PlayShooterWarning();
            hint = "DODGE!";
        }
        if (next == State.Cooldown) hint = "ATTACK NOW!";
        if (next == State.Dead) hint = "DEFEATED";

        ui.hudDisplay.ShowBoss(HP, stats.maxHP, hint);
    }

    protected override void Tick()
    {
        switch (state)
        {
            case State.Idle:
                Face(TargetPosition.x);
                if (timer >= stats.scanInterval && CanSeePlayer() && BothVisible())
                    SetState(State.Aim);
                break;

            case State.Aim:
                Face(TargetPosition.x);
                if (timer < stats.windUp) break;

                Vector2 direction = (TargetPosition - Position).normalized;
                if (BothVisible() && ClearLine(TargetPosition))
                    Fire(direction);

                SetState(State.Cooldown);
                break;

            case State.Cooldown:
                if (timer >= stats.cooldown)
                    SetState(State.Idle);
                break;
        }
    }

    void Fire(Vector2 direction)
    {
        GameAudio.Instance.PlayShoot();
        EnemyProjectile shot = Instantiate(projectilePrefab, Position, Quaternion.identity);
        shot.transform.localScale = Vector3.one * stats.projectileScale;
        shot.Launch(direction * stats.projectileSpeed,
            stats.projectileLifetime, stats.damage, walls, view);
    }

    public void TakeHit(int damage, Vector3 point)
    {
        if (HP <= 0) return;
        if (state != State.Cooldown) return;
        if (!ui.IsPlaying) return;

        HP = Mathf.Max(0, HP - damage);
        juice.BossHit(picture, point, HP == 0);
        GameAudio.Instance.PlayHurt();

        if (HP == 0)
        {
            GetComponent<Collider2D>().enabled = false;
            SetState(State.Dead);
            GameAudio.Instance.PlayDeath();
            StartCoroutine(Die());
        }
        else
        {
            ui.hudDisplay.ShowBoss(HP, stats.maxHP, "ATTACK NOW!");
        }
    }

    IEnumerator Die()
    {
        yield return juice.Dissolve(picture);
        ui.bossDefeated = true;
        Destroy(gameObject);
    }
}
