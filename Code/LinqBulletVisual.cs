using UnityEngine;

public class LinqBulletVisual : MonoBehaviour
{
    public bool IsActive { get; set; }

    private Vector2 direction;
    private float speed;
    private float damage;
    private int layerMask;
    private string shooterTeamId;
    private int shooterId;
    private AttackType attackType;
    private ArmorType targetArmorType;
    private float lifeTimer;
    private Vector2 currentPos;

    public void Init(
        Vector2 dir,
        float spd,
        float dmg,
        int mask,
        string shooterTeamId,
        int shooterId,
        AttackType attackType,
        ArmorType targetArmorType,
        float life)
    {
        direction = dir.normalized;
        speed = spd;
        damage = dmg;
        layerMask = mask;
        this.shooterTeamId = shooterTeamId;
        this.shooterId = shooterId;
        this.attackType = attackType;
        this.targetArmorType = targetArmorType;
        lifeTimer = life;
        currentPos = transform.position;
    }

    private void Update()
    {
        if (!IsActive) return;

        lifeTimer -= Time.deltaTime;
        if (lifeTimer <= 0f)
        {
            Return();
            return;
        }

        Vector2 nextPos = currentPos + direction * speed * Time.deltaTime;
        Vector2 stepVector = nextPos - currentPos;
        float stepDistance = stepVector.magnitude;

        if (stepDistance > 0f)
        {
            RaycastHit2D hit = Physics2D.Raycast(currentPos, stepVector.normalized, stepDistance, layerMask);
            if (hit.collider != null)
            {
                var unit = hit.collider.GetComponent<StageUnit>();
                if (unit != null)
                {
                    int hitId = unit.GetEntityId().value;
                    if (hitId != shooterId && unit.TeamId != shooterTeamId)
                    {
                        var packet = new DamagePacket(damage, shooterId, hitId, "bullet", targetArmorType, attackType);
                        unit.ApplyFinalDamage(in packet);
                        Debug.Log($"LinqBullet hit {unit.name} for {damage} damage");
                    }
                    else
                    {
                        Debug.Log($"LinqBullet ignored friendly/self: {unit.name}");
                    }
                }
                Return();
                return;
            }
        }

        currentPos = nextPos;
        transform.position = nextPos;
    }

    public void Return()
    {
        IsActive = false;
        gameObject.SetActive(false);
        LinqBullet.Instance?.ReturnVisual(this);
    }

    private void OnDisable()
    {
        IsActive = false;
        LinqBullet.Instance?.ReturnVisual(this);
    }
}
