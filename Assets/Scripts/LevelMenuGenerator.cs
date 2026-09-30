using UnityEngine;

public class LevelMenuGenerator : MonoBehaviour
{
    [SerializeField] private int levelCount;
    [SerializeField] private int completedLevelCount;
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private Transform rutPanel;
    private void Awake()
    {
        ClearRut();
        GenerateLevelButtons();
    }

    private void GenerateLevelButtons()
    {
        for (int i = 0; i < levelCount; i++)
        {
            var instance = Instantiate(buttonPrefab,rutPanel);
            if (instance.TryGetComponent(out LevelButton btn))
            {
                int levelNumber = i + 1;
                int starCount = Random.Range(1, 4);
                if (i == completedLevelCount)
                {
                    btn.Init(levelNumber, 0, true);
                }
                else
                {
                    btn.Init(levelNumber, starCount, i < completedLevelCount);
                }
            }
        }
    }
    private void ClearRut()
    {
        for(int i = 0;i < rutPanel.childCount; i++)
        {
            Destroy(rutPanel.GetChild(i).gameObject);
        }
    }
}
