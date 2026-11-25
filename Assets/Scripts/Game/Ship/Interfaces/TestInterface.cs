using UnityEngine;
using UnityEngine.UI;

public class TestInterface : MonoBehaviour
{
    [SerializeField] private Button button1;
    [SerializeField] private Button button2;

    private void Start()
    {
        button1.onClick.AddListener(Button1Click);
        button2.onClick.AddListener(Button2Click);
    }

    private void Button1Click()
    {
        Debug.Log("Hello!");
    }

    private void Button2Click()
    {
        Debug.Log("Howdy!");
    }
}