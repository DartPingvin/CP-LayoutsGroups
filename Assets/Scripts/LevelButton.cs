using TMPro;
using UnityEngine;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelNumberText;

    public void init(int levelNumber)
    {
        levelNumberText.text = $"{levelNumber}";
    }
}
