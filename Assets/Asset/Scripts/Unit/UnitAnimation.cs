
using UnityEngine;
using System.Collections;

public class UnitAnimation : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private Animator animator;

    [Header("State Names")]
    public string idleAnimation = "KnightIdle";
    public string walkAnimation = "KnightWalk";
    public string attackAnimation = "SwordAttack";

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
        yield return new WaitForSeconds(0.5f);

        PlayIdle();
        attackRoutine = null;
    }
}
