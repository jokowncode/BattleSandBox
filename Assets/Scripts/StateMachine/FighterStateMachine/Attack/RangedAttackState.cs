
using UnityEngine;

public class RangedAttackState : AttackState {

    [SerializeField] protected PoolGO BulletPrefab;
    
    protected override void NormalAttack(){
        if(AttackParticle) AttackParticle.Play();
        
        Vector3 attackPos = Controller.AttackCaster.localPosition;
        float horizontalForward = Mathf.Sign(Controller.Move.RendererTransform.localScale.x);
        attackPos.x *= horizontalForward;
        attackPos = Controller.transform.TransformPoint(attackPos);

        Vector3 targetPos = AttackTarget.Center.position;
        Vector3 attackVec = (targetPos - attackPos).normalized;
        
        // Bullet bullet = Instantiate(BulletPrefab, attackPos, Quaternion.LookRotation(attackVec));

        PoolGO go = PoolManager.Instance.GetGameObject(this.BulletPrefab, null);
        if (!go.TryGetComponent(out Bullet bullet)) return;

        bullet.transform.position = attackPos;
        bullet.transform.rotation = Quaternion.LookRotation(attackVec);
        
        EffectData damageMsg = GetEffectData();
        bullet.SetDamageMessage(damageMsg);
        bullet.SetTarget(this.AttackTarget.Center);
#if DEBUG_MODE
        Debug.Log($"{this.gameObject.name} Attack(Ranged) : {damageMsg.Value}");
        Controller.TotalDamage += damageMsg.Value;
#endif
    }
}
