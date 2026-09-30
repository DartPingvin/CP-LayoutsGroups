using TMPro;
using UnityEngine;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI levelNumberText;
    [SerializeField] private GameObject[] stars;
    [SerializeField] private GameObject starsRut;
    [SerializeField] private GameObject locker;

    public void Init(int levelNumber, int starCount, bool isCompleated)
    {
        levelNumberText.text = $"{levelNumber}";
        if (isCompleated)
        {
            if (starCount > 0)
            {
                for (int i = 0; i < stars.Length; i++)
                {
                    stars[i].SetActive(i < starCount);
                }
            }
            else
            {
                starsRut.SetActive(false);
            }
        }
        else
        {
            locker.SetActive(true);
        }
    }
}
