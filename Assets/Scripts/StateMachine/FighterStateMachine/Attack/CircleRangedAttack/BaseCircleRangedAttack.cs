
using UnityEngine;

public abstract class BaseCircleRangedAttack : RangedAttackState {

    [Header("Circle Attack")]
    [SerializeField] private float InitialDistance = 0.5f;
    [SerializeField] private float TotalAngle = 360.0f;
    [SerializeField] private float IntervalAngle = 60.0f;
    
    protected override abstract bool SpecialAttackCondition();

    protected override void SpecialAttack() {
        for (float a = -TotalAngle / 2.0f; a <= TotalAngle / 2.0f; a += IntervalAngle) {
            Vector3 rotVec = (Quaternion.AngleAxis(a, Vector3.up) * Vector3.right).normalized;
            Vector3 pos = this.Controller.Center.position + InitialDistance * rotVec;
            
            // Bullet bullet = Instantiate(BulletPrefab, pos, Quaternion.LookRotation(rotVec));

            PoolGO go = PoolManager.Instance.GetGameObject(this.BulletPrefab, null);
            if (!go.TryGetComponent(out Bullet bullet)) return;

            bullet.transform.position = pos;
            bullet.transform.rotation = Quaternion.LookRotation(rotVec);
            
            EffectData damageMsg = GetEffectData();
            bullet.SetDamageMessage(damageMsg);
            bullet.SetTargetDir(rotVec);
        }
    }
}

