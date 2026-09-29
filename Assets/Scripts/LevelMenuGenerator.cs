using UnityEngine;

public class LevelMenuGenerator : MonoBehaviour
{
    [SerializeField] private int levelCount;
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
            Instantiate(buttonPrefab, rutPanel);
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
