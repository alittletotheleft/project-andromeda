using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;

public enum Directions
{
    N = 0,
    E = 1,
    S = 2,
    W = 3
}

public struct SequenceItem
{
    public Directions direction { get; set; }
    public bool isCorrect { get; set; }

    public SequenceItem(Directions direction, bool isCorrect)
    {
        this.direction = direction;
        this.isCorrect = isCorrect;
    }
}

public class NavSequenceManager : MonoBehaviour
{
    private static readonly int ListSize = 8;

    [Header("Prefab")]
    [SerializeField] private GameObject directionPrefab;

    [Header("Nav Sequence Displays")]
    [SerializeField] private Transform CopySequenceUI;
    [SerializeField] private Transform OutputSequenceUI;
    [SerializeField] private GameObject SequenceErrorOverlay;

    [Header("Colors")]
    [SerializeField] private Color correctColor = new Color(0.49f, 0.99f, 0f); 
    [SerializeField] private Color wrongColor = new Color(0.95f, 0.35f, 0.35f); 

    private int copyPointer = 0;
    private List<Directions> copySequenceList;
    private List<SequenceItem> outputSequenceList;
    private List<TMP_Text> copySequenceTexts = new List<TMP_Text>();

    [FormerlySerializedAs("OnFuckingDieIwwanttoDieEvent")] [SerializeField] private VoidEvent OnCorrectNavSequenceInput;
    [SerializeField] private VoidEvent OnThePlayerSucksASsEvent;

    private readonly List<Directions> directions = new List<Directions>()
    {
        Directions.N,
        Directions.E,
        Directions.S,
        Directions.W
    };

    public bool IsWin = false;
    public int directionOffset { get; private set; }
    public event System.Action<int> OnOffsetChanged;

    public void StartScreen()
    {
        copyPointer = 0;
        ClearUI();
        RandomizeOffset();
        InitializeSequences();
        PopulateCopySequenceUI();
        UpdateCopyPointerUnderline();
    }

    private void ClearUI()
    {
        foreach (Transform child in CopySequenceUI) Destroy(child.gameObject);
        foreach (Transform child in OutputSequenceUI) Destroy(child.gameObject);
        copySequenceTexts.Clear();
        SequenceErrorOverlay.SetActive(false);
    }

    private void InitializeSequences()
    {
        copySequenceList = new List<Directions>(ListSize);
        for (var j = 0; j < ListSize; j++)
        {
            copySequenceList.Add(directions[Random.Range(0, directions.Count)]);
        }
        outputSequenceList = new List<SequenceItem>(ListSize);
    }

    private void PopulateCopySequenceUI()
    {
        for (int i = 0; i < copySequenceList.Count; i++)
        {
            GameObject itemObj = Instantiate(directionPrefab, CopySequenceUI);
            TMP_Text text = itemObj.GetComponentInChildren<TMP_Text>();
            text.text = copySequenceList[i].ToString();
            copySequenceTexts.Add(text);
        }
    }

    private void UpdateCopyPointerUnderline()
    {
        for (int i = 0; i < copySequenceTexts.Count; i++)
        {
            if (i == copyPointer)
                copySequenceTexts[i].fontStyle |= FontStyles.Underline;
            else
                copySequenceTexts[i].fontStyle &= ~FontStyles.Underline;
        }
    }

    private void RandomizeOffset()
    {
        directionOffset = Random.Range(0, directions.Count);
        OnOffsetChanged?.Invoke(directionOffset);
    }

    private Directions TransformDirectionInput(Directions direction)
    {
        int count = directions.Count;
        return directions[((int)direction - directionOffset + count) % count];
    }

    private bool IsDirCorrect(Directions direction)
    {
        return copySequenceList[copyPointer] == direction;
    }

    private void PushInput(Directions direction)
    {
        if (copyPointer >= ListSize)
        {
            return;
        }
        ;

        Directions newDirection = TransformDirectionInput(direction);
        bool isCorrect = IsDirCorrect(newDirection);

        outputSequenceList.Add(new SequenceItem(newDirection, isCorrect));
        SpawnOutputItem(newDirection, isCorrect);

        copyPointer++;
        UpdateCopyPointerUnderline();

        if (copyPointer >= ListSize)
        {
            OnSequenceComplete();
        }
        else
        {
            RandomizeOffset();
        }
    }

    private void SpawnOutputItem(Directions dir, bool isCorrect)
    {
        GameObject newChild = Instantiate(directionPrefab, OutputSequenceUI);
        TMP_Text text = newChild.GetComponentInChildren<TMP_Text>();
        text.text = dir.ToString();
        text.color = isCorrect ? correctColor : wrongColor;
    }

    private bool IsSequenceCorrect()
    {
        bool isCorrect = false;
        for (int j = 0; j < outputSequenceList.Count; j++)
        {
            isCorrect = outputSequenceList[j].isCorrect;
            if (!isCorrect) break;
        }
        return isCorrect;
    }

    private void OnSequenceComplete()
    {
        // Handle win/loss evaluation here
        IsWin = IsSequenceCorrect();
        if (!IsWin)
        {
            StartCoroutine(DisplaySequenceError());
        }
        else
        {
            OnCorrectNavSequenceInput.Invoke();
        }
    }

    IEnumerator DisplaySequenceError()
    {
        SequenceErrorOverlay.SetActive(true);
        yield return new WaitForSeconds(2f);
        SequenceErrorOverlay.SetActive(false);
        StartScreen();
    }

    public void InputNorth() => PushInput(Directions.N);
    public void InputSouth() => PushInput(Directions.S);
    public void InputEast() => PushInput(Directions.E);
    public void InputWest() => PushInput(Directions.W);
}