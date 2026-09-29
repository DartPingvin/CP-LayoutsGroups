using UnityEngine;
using UnityEngine.UI;

public class TransitionButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private GameObject currentScreen;
    [SerializeField] private GameObject nextScreen;

    private void Awake()
    {
        button.onClick.AddListener(DoTransition);
    }

    private void DoTransition()
    {
        currentScreen.SetActive(false);
        nextScreen.SetActive(true);
    }
}
