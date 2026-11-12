using UnityEngine;
using TMPro;

public abstract class EnemyBrain : MonoBehaviour
{
    [SerializeField] protected Color normalColor = Color.white;
    [SerializeField] Color warningColor = new Color(1f, .2f, .15f);
    [SerializeField] protected LayerMask walls = 1 << 6;

    [SerializeField] protected EnemyStats stats;
    [SerializeField] protected TMP_Text stateLabel;
    [SerializeField] protected PlayerHealth target;
    [SerializeField] protected Collider2D targetBody;
    [SerializeField] protected Camera view;
    [SerializeField] protected SpriteRenderer picture;
    protected int facing = 1;
    protected float timer;
    protected GameUI ui;
    protected Vector2 Position => transform.position;
    protected Vector2 TargetPosition => targetBody.bounds.center;

    public void SetTarget(GameUI gameUI)
    {
        ui = gameUI;
        Player player = ui.player;
        target = player.GetComponent<PlayerHealth>();
        targetBody = player.GetComponent<Collider2D>();
        view = ui.view;
    }

    protected virtual void Start()
    {
        if (!ReferencesAssigned())
        {
            Debug.LogError("Assign enemy stats, renderer and level references in the Inspector.", this);
            enabled = false;
            return;
        }
        picture.color = normalColor;
        if (stateLabel) stateLabel.gameObject.SetActive(Application.isEditor || Debug.isDebugBuild);
    }

    bool ReferencesAssigned()
    {
        if (!ui) return false;
        if (!stats) return false;
        if (!target) return false;
        if (!targetBody) return false;
        if (!view) return false;
        if (!picture) return false;
        return true;
    }

    void FixedUpdate()
    {
        if (!ui.IsPlaying) return;
        timer += Time.fixedDeltaTime;
        Tick();
    }

    protected abstract void Tick();

    protected bool CanSeePlayer()
    {
        Vector2 toPlayer = TargetPosition - Position;

        if (toPlayer.magnitude > stats.visionRange)
            return false;

        Vector2 forward = Vector2.right * facing;
        if (Vector2.Angle(forward, toPlayer) > stats.visionAngle * .5f)
            return false;

        return ClearLine(TargetPosition);
    }

    protected bool ClearLine(Vector2 destination)
    {
        Vector2 offset = destination - Position;
        RaycastHit2D hit = Physics2D.Raycast(Position, offset.normalized, offset.magnitude, walls);
        return hit.collider == null;
    }

    protected bool BothVisible()
    {
        if (!Visible(view, Position)) return false;
        return Visible(view, TargetPosition);
    }

    public static bool Visible(Camera camera, Vector2 point)
    {
        Vector3 screenPoint = camera.WorldToViewportPoint(point);
        if (screenPoint.z <= 0) return false;
        if (screenPoint.x <= 0 || screenPoint.x >= 1) return false;
        if (screenPoint.y <= 0 || screenPoint.y >= 1) return false;
        return true;
    }

    protected void Face(float targetX)
    {
        if (!Mathf.Approximately(targetX, Position.x))
        {
            if (targetX > Position.x) facing = 1;
            else facing = -1;
        }
        picture.flipX = facing < 0;
    }

    protected bool StepToward(float targetX, float speed)
    {
        Face(targetX);
        float nextX = Mathf.MoveTowards(Position.x, targetX, speed * Time.fixedDeltaTime);
        Vector2 nextPosition = new Vector2(nextX, Position.y);
        if (!ClearLine(nextPosition))
            return true;
        transform.position = nextPosition;
        return Mathf.Approximately(nextX, targetX);
    }

    protected void Warn()
    {
        picture.color = warningColor;
    }

    protected void Recover()
    {
        picture.color = normalColor;
    }

    void LateUpdate()
    {
        if (!Application.isEditor && !Debug.isDebugBuild) return;
        if (stateLabel && view)
        {
            stateLabel.transform.rotation = view.transform.rotation;
        }
        if (targetBody) Debug.DrawRay(Position, TargetPosition - Position, CanSeePlayer() ? Color.green : Color.red);
    }

    void OnDrawGizmosSelected()
    {
        if (!stats) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, stats.visionRange);
        Vector3 forward = Vector3.right * facing;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0, 0, -stats.visionAngle / 2f) * forward * stats.visionRange);
        Gizmos.DrawRay(transform.position, Quaternion.Euler(0, 0, stats.visionAngle / 2f) * forward * stats.visionRange);
    }
}
