using System.Collections;
using UnityEngine;

public class TransitionManager : MonoBehaviour
{
    [SerializeField] private GameObject transitionScreen;
    [SerializeField] private Animator transitionScreenAnimator;
    private bool isTransitioning;

    private static readonly int FadeInHash = Animator.StringToHash("TransitionFadeIn");
    private static readonly int FadeOutHash = Animator.StringToHash("TransitionFadeOut");
    private static readonly int FadeInTriggerHash = Animator.StringToHash("FadeIn");
    private static readonly int FadeOutTriggerHash = Animator.StringToHash("FadeOut");

    private void Awake()
    {
        transitionScreen.SetActive(false);
        isTransitioning = false;
    }

    private IEnumerator FadeIn(TransitionEventOptions options)
    {
        transitionScreen.SetActive(true);
        isTransitioning = true;

        Debug.Log($"{name}: Attempting fade in...");
        transitionScreenAnimator.ResetTrigger(FadeOutTriggerHash);
        transitionScreenAnimator.SetTrigger(FadeInTriggerHash);
        yield return WaitForStateComplete(FadeInHash);
        Debug.Log($"{name}: Fade in complete.");

        isTransitioning = false;
        options.callback?.Invoke();
    }

    private IEnumerator FadeOut(TransitionEventOptions options)
    {
        transitionScreen.SetActive(true);
        isTransitioning = true;

        Debug.Log($"{name}: Attempting fade out...");
        transitionScreenAnimator.ResetTrigger(FadeInTriggerHash);
        transitionScreenAnimator.SetTrigger(FadeOutTriggerHash);
        yield return WaitForStateComplete(FadeOutHash);
        Debug.Log($"{name}: Fade out complete.");

        isTransitioning = false;
        transitionScreen.SetActive(false);
        options.callback?.Invoke();
    }

    // So..what's going on here lad?
    private IEnumerator WaitForStateComplete(int targetStateHash)
    {
        while (transitionScreenAnimator != null &&
               transitionScreenAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash != targetStateHash)
        {
            yield return null;
        }

        while (transitionScreenAnimator != null &&
               (transitionScreenAnimator.IsInTransition(0) ||
                (transitionScreenAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash == targetStateHash &&
                 transitionScreenAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)))
        {
            yield return null;
        }
    }

    public void OnTransitionFadeIn(TransitionEventOptions options)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeIn(options));
    }

    public void OnTransitionFadeOut(TransitionEventOptions options)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeOut(options));
    }
}
