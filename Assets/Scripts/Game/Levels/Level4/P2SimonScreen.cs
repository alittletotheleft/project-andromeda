using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class P2SimonScreen : BaseRefreshScreen
{
    [SerializeField] private GameObject cleanseView;
    [SerializeField] private GameObject infectOverlay;
    [SerializeField] private GameObject successImage;

    [Header("Error & Game Over UI")]
    [SerializeField] private GameObject errorOverlay;
    [SerializeField] private TMP_Text errorText;
    
    private int screenId;
    private bool flashing = false;
    private Coroutine successCoroutine;
    
    public event Action<int> OnScreenClick;
    public bool IsCorrect { get; private set; } = false;
    public int ScreenId => screenId;

    public void SetId(int id)
    {
        screenId = id;
    }

    public void SubmitClick()
    {
        OnScreenClick?.Invoke(screenId);
    }

    public void StartScreen()
    {
        if (successCoroutine != null)
        {
            StopCoroutine(successCoroutine);
            successCoroutine = null;
        }

        IsCorrect = false;
        flashing = false;
        if (cleanseView != null) cleanseView.SetActive(false);
        if (infectOverlay != null) infectOverlay.SetActive(false);
        if (successImage != null) successImage.SetActive(false);
        ShowErrorOverlay(false);
    }

    public void ShowErrorMessage(string message)
    {
        if (errorText != null) errorText.text = message;
        ShowErrorOverlay(true);
    }

    public void ShowErrorOverlay(bool show)
    {
        if (errorOverlay != null) errorOverlay.SetActive(show);
    }

    public IEnumerator FlashInfect(float duration = 1f)
    {
        flashing = true;
        RefreshDisplay();
        yield return new WaitForSeconds(duration);
        flashing = false;
        RefreshDisplay();
    }

    public void FlashSuccess(float duration = 1.5f)
    {
        if (successCoroutine != null)
        {
            StopCoroutine(successCoroutine);
        }
        successCoroutine = StartCoroutine(FlashSuccessRoutine(duration));
    }

    private IEnumerator FlashSuccessRoutine(float duration)
    {
        IsCorrect = true;
        RefreshDisplay();
        yield return new WaitForSeconds(duration);
        IsCorrect = false;
        RefreshDisplay();
        successCoroutine = null;
    }

    public void DisplayCleanse()
    {
        if (cleanseView != null)
        {
            cleanseView.SetActive(true);
        }
    }

    // GUI updates
    protected override void RefreshDisplay()
    {
        if (infectOverlay != null) infectOverlay.SetActive(flashing);
        if (successImage != null) successImage.SetActive(IsCorrect);
    }

    // Coroutine while screen is active
    protected override IEnumerator CoroutineUpdate()
    {
        RefreshDisplay();
        yield return null;
    }
}