using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
    public GameObject tabPrefab;  // Drag your tab prefab to this field in the Inspector

    void Start()
    {
       
        // Add more tabs as needed
    }

    void AddTab(string tabName)
    {
        GameObject tab = Instantiate(tabPrefab, transform);
        if(tab.GetComponentInChildren<TextMeshProUGUI>())
            tab.GetComponentInChildren<TextMeshProUGUI>().text = tabName;  // Assuming the prefab has a TextMeshProUGUI component
    }
}
