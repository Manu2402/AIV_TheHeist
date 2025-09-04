using System.Collections.Generic;
using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] protected SkinnedMeshRenderer enemyMainRenderer;
    [SerializeField] protected Animator enemyAnimator;

    public Animator EnemyAnimator
    {
        get { return enemyAnimator; }
        set { enemyAnimator = value; }
    }

    #region AnimatorMethods

    public void SetAnimatorParameter(string name)
    {
        enemyAnimator.SetTrigger(Animator.StringToHash(name));
    }

    public void SetAnimatorParameter(string name, bool value)
    {
        enemyAnimator.SetBool(Animator.StringToHash(name), value);
    }

    public void SetAnimatorParameter(string name, float value)
    {
        enemyAnimator.SetFloat(Animator.StringToHash(name), value);
    }

    public void SetAnimatorParameter(string name, int value)
    {
        enemyAnimator.SetInteger(Animator.StringToHash(name), value);
    }

    public void SetAnimatorTimeScale(float timeScale)
    {
        enemyAnimator.speed = timeScale;
    }

    #endregion //AnimatorMethods

    #region Mono

    private void Awake()
    {
        GetMesh();
        enemyAnimator = GetComponent<Animator>();
    }

    #endregion

    private void GetMesh()
    {
        SkinnedMeshRenderer[] meshRenderers = GetComponentsInChildren<SkinnedMeshRenderer>();
        List<SkinnedMeshRenderer> characterMeshes = new List<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer meshRenderer in meshRenderers)
        {
            if (meshRenderer.name.StartsWith("Character"))
            {
                characterMeshes.Add(meshRenderer);
            }
        }

        int randomIndex = Random.Range(0, characterMeshes.Count);

        if (characterMeshes.Count > 0)
        {
            characterMeshes[randomIndex].enabled = true;
            enemyMainRenderer = characterMeshes[randomIndex];
        }

        foreach (SkinnedMeshRenderer meshRenderer in characterMeshes)
        {
            if (meshRenderer != characterMeshes[randomIndex])
            {
                meshRenderer.enabled = false;
            }
        }
    }

    public bool CheckAnimationInAnimator(string[] animationNames)
    {
        if (!enemyAnimator.IsInTransition(1))
        {
            AnimatorStateInfo stateInfo = enemyAnimator.GetCurrentAnimatorStateInfo(1);
            foreach (string animationName in animationNames)
            {
                if (stateInfo.IsName(animationName))
                {
                    return false;
                }
            }
        }

        return true;
    }
}