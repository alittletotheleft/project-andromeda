using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class SimonSaysManager : MonoBehaviour
{
    [Header("Attempts & Failure Settings")]
    [SerializeField] private int maxAttempts = 3;
    [SerializeField] private float errorFlashDuration = 1.5f;

    [Header("Game Progression Settings")]
    [SerializeField] private int maxLevel = 5;
    [SerializeField] private float flashDuration = 1f;
    [SerializeField] private float successFlashDuration = 1.5f;
    [SerializeField] private float delayBetweenFlashes = 0.25f;
    [SerializeField] private float delayBetweenRounds = 1.6f;

    public event Action OnSimonSaysCompleted;
    public event Action OnSimonSaysFailed;

    private List<P2SimonScreen> _p2SimonScreens = new List<P2SimonScreen>();
    private List<int> _order = new List<int>();
    private int currId = 0;
    private int level = 1;
    private int remainingAttempts;
    private int inputIndex = 0;
    private bool isAcceptingInput = false;
    private Coroutine gameRoutine;

    public void AddScreen(P2SimonScreen p2SimonScreen)
    {
        if (p2SimonScreen == null || _p2SimonScreens.Contains(p2SimonScreen)) return;

        p2SimonScreen.SetId(currId++);
        p2SimonScreen.OnScreenClick += HandleScreenClicked;
        _p2SimonScreens.Add(p2SimonScreen);
    }

    public void ClearScreens()
    {
        foreach (var screen in _p2SimonScreens)
        {
            if (screen != null)
            {
                screen.OnScreenClick -= HandleScreenClicked;
            }
        }
        _p2SimonScreens.Clear();
        currId = 0;
    }

    public void StartGame()
    {
        StopGame();
        level = 1;
        remainingAttempts = maxAttempts;
        PlayRound();
    }

    public void StopGame()
    {
        isAcceptingInput = false;
        if (gameRoutine != null)
        {
            StopCoroutine(gameRoutine);
            gameRoutine = null;
        }
        RestartScreens();
    }

    private void PlayRound()
    {
        if (gameRoutine != null)
        {
            StopCoroutine(gameRoutine);
        }

        GenerateList(level);
        RestartScreens();
        gameRoutine = StartCoroutine(FlashSequenceRoutine());
    }

    private void GenerateList(int size)
    {
        _order = new List<int>();
        for (int j = 0; j < size; j++)
        {
            _order.Add(Random.Range(0, _p2SimonScreens.Count));
        }
    }

    private void RestartScreens()
    {
        foreach (P2SimonScreen screen in _p2SimonScreens)
        {
            if (screen != null)
            {
                screen.StartScreen();
            }
        }
    }

    private IEnumerator FlashSequenceRoutine()
    {
        isAcceptingInput = false;
        yield return new WaitForSeconds(0.4f);

        // flash sequence
        for (int i = 0; i < _order.Count; i++)
        {
            int targetId = _order[i];
            P2SimonScreen screen = GetScreenById(targetId);

            if (screen != null)
            {
                yield return StartCoroutine(screen.FlashInfect(flashDuration));
                yield return new WaitForSeconds(delayBetweenFlashes);
            }
        }

        // prepare for player input
        inputIndex = 0;
        foreach (P2SimonScreen screen in _p2SimonScreens)
        {
            if (screen != null) screen.DisplayCleanse();
        }
        isAcceptingInput = true;
    }

    private void HandleScreenClicked(int clickedId)
    {
        if (!isAcceptingInput || _order.Count == 0) return;

        int expectedId = _order[inputIndex];

        if (clickedId == expectedId)
        {
            P2SimonScreen clickedScreen = GetScreenById(clickedId);
            if (clickedScreen != null)
            {
                clickedScreen.FlashSuccess(successFlashDuration);
            }

            inputIndex++;

            if (inputIndex >= _order.Count)
            {
                isAcceptingInput = false;
                level++;

                if (level > maxLevel)
                {
                    gameRoutine = StartCoroutine(CompleteMinigameRoutine());
                }
                else
                {
                    gameRoutine = StartCoroutine(NextLevelRoutine());
                }
            }
        }
        else
        {
            // Failure logic
            isAcceptingInput = false;
            remainingAttempts--;

            if (remainingAttempts > 0)
            {
                gameRoutine = StartCoroutine(HandleMistakeRoutine());
            }
            else
            {
                gameRoutine = StartCoroutine(SelfDestructRoutine());
            }
        }
    }

    private IEnumerator HandleMistakeRoutine()
    {
        // Broadcast error message across screens
        string errorMsg = $"Error: {remainingAttempts} attempts remaining";
        foreach (var screen in _p2SimonScreens)
        {
            if (screen != null) screen.ShowErrorMessage(errorMsg);
        }

        yield return new WaitForSeconds(errorFlashDuration);
        
        level = 1;
        PlayRound();
    }

    private IEnumerator SelfDestructRoutine()
    {
        for (int count = 3; count >= 0; count--)
        {
            string failMsg = $"ANTIVIRUS FAILED. CLOUD HAS TAKEN OVER. SELF-DESTRUCT IN {count}";
            foreach (var screen in _p2SimonScreens)
            {
                if (screen != null) screen.ShowErrorMessage(failMsg);
            }
            yield return new WaitForSeconds(1.0f);
        }

        OnSimonSaysFailed?.Invoke();
    }

    private IEnumerator CompleteMinigameRoutine()
    {
        yield return new WaitForSeconds(successFlashDuration);
        OnSimonSaysCompleted?.Invoke();
    }

    private IEnumerator NextLevelRoutine()
    {
        yield return new WaitForSeconds(delayBetweenRounds);
        PlayRound();
    }

    private P2SimonScreen GetScreenById(int id)
    {
        return _p2SimonScreens.Find(s => s != null && s.ScreenId == id);
    }

    private void OnDestroy()
    {
        ClearScreens();
    }
}