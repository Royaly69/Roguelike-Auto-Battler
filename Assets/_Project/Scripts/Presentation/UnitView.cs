using UnityEngine;

public class UnitView : MonoBehaviour
{
    [SerializeField] private float pulseDuration = 0.15f;
    [SerializeField] private HealthBar healthBarPrefab;

    private Battle battle;
    private Unit unit;
    private GridSpace space;

    private Vector3 moveFrom, moveTo;
    private float moveDuration, moveElapsed;
    private float pulseTimer;
    private Vector3 baseScale;
    public Unit Unit => unit;

    public void Init(Battle battle, Unit unit, GridSpace runner, Color color)
    {
        this.battle = battle;
        this.unit = unit;
        this.space = runner;
        baseScale = transform.localScale;

        var rend = GetComponentInChildren<Renderer>();
        if (rend != null) rend.material.color = color;

        transform.position = runner.CellToWorld(unit.Cell);
        moveFrom = moveTo = transform.position;
        transform.rotation = Quaternion.Euler(0f, unit.Team == Team.Player ? 0f : 180f, 0f);   // face the opposing side

        battle.OnUnitMoved += HandleMoved;
        battle.OnAttack += HandleAttack;
        battle.OnUnitDied += HandleDied;
        if (healthBarPrefab != null) Instantiate(healthBarPrefab).Init(unit, transform);
    }

    private void OnDestroy()
    {
        if (battle == null) return;
        battle.OnUnitMoved -= HandleMoved;
        battle.OnAttack -= HandleAttack;
        battle.OnUnitDied -= HandleDied;
    }

    private void HandleMoved(Unit u, GridPos from, GridPos to, float duration)
    {
        if (u != unit) return;

        moveFrom = transform.position;
        moveTo = space.CellToWorld(to);
        moveDuration = duration;
        moveElapsed = 0f;
        FaceTowards(moveTo);
    }

    private void HandleAttack(Unit attacker, Unit target)
    {
        if (attacker != unit) return;

        pulseTimer = pulseDuration;
        FaceTowards(space.CellToWorld(target.Cell));
    }

    private void HandleDied(Unit dead, Unit killer)
    {
        if (dead == unit) Destroy(gameObject);
    }

    private void FaceTowards(Vector3 worldPos)
    {
        Vector3 dir = worldPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
    }

    private void Update()
    {
        if (moveElapsed < moveDuration)
        {
            moveElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(moveElapsed / moveDuration);
            transform.position = Vector3.Lerp(moveFrom, moveTo, t);
        }

        if (pulseTimer > 0f)
        {
            pulseTimer -= Time.deltaTime;
            float t = 1f - Mathf.Clamp01(pulseTimer / pulseDuration);
            transform.localScale = baseScale * (1f + 0.3f * Mathf.Sin(t * Mathf.PI));
        }
        else
        {
            transform.localScale = baseScale;
        }
    }
}