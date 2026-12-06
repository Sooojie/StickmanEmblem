
using UnityEngine;
using System.Collections;

public class UnitAnimation : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Header("State Names")]
    [SerializeField] public string idleAnimation;
    [SerializeField] public string walkAnimation;
    [SerializeField] public string attackAnimation;

    [SerializeField] private float attackDuration = 0.6f;

    private Coroutine attackRoutine;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    public void PlayIdle()
    {
        animator.Play(idleAnimation);
    }

    public void PlayWalk()
    {
        animator.Play(walkAnimation);
    }

    public void PlayAttack()
    {
        if (attackRoutine != null)
            StopCoroutine(attackRoutine);

        attackRoutine = StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        animator.Play(attackAnimation, 0, 0f);

        //allow animation to play out
        yield return new WaitForSeconds(attackDuration);

        PlayIdle();
        attackRoutine = null;
    }
}
