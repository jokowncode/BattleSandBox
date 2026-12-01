using UnityEngine;

public class CircleRangedAttackByAttackTimes : BaseCircleRangedAttack {

    [Header("Trigger")]
    [SerializeField] private int TriggerSpecialAttackInterval = 4;
    
    private int AttackTimes;

    protected override void NormalAttack() {
        base.NormalAttack();
        this.AttackTimes += 1;
    }
    
    protected override bool SpecialAttackCondition() {
        if (this.TriggerSpecialAttackInterval == 0) return true;
        return (this.AttackTimes + 1) % this.TriggerSpecialAttackInterval == 0;
    }
}