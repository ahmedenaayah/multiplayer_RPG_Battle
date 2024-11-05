using UnityEngine;
using UnityEngine.UI;

public class PreBattle : MonoBehaviour
{
    [SerializeField] private Button attackButton;
    
    void Start()
    {
        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(Attack);
    }

    private void Attack()
    {
        LevelManager.showCurrentPlayerToPlay = true;
        SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE);
    }
     
}
