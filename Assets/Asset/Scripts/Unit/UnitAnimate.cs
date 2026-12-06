using UnityEngine;

public class UnitAnimate : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private static readonly int AttackHash =
        Animator.StringToHash("Attack");

    private static readonly int CritAttackHash =
        Animator.StringToHash("CritAttack");

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int IsDeadHash =
        Animator.StringToHash("IsDead");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void SetMoving(bool moving)
    {
        animator.SetBool(IsMovingHash, moving);
    }

    public void PlayAttack()
    {
        animator.SetTrigger(AttackHash);
    }

    public void PlayCritAttack()
    {
        animator.SetTrigger(CritAttackHash);
    }

    public void PlayDeath()
    {
        animator.SetBool(IsDeadHash, true);
    }
}