using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PreBattle : MonoBehaviour
{
    [SerializeField] private VillainsData villainData;
    [SerializeField] private Button attackButton;
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private TextMeshProUGUI bossHpText;
    [SerializeField] private TextMeshProUGUI playerHpText;
    void Start()
    {
        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(Attack);

        var bossHp = villainData.Data[0].maxHP;
        bossHpText.text = bossHp.ToString() + " / " + bossHp.ToString();

        var playerHp = bossHp - Random.Range(1000,2000);
        var hp = playerHp + Random.Range(100, 500);
        playerHpText.text = hp.ToString() + " / " + playerHp.ToString();

        playerHpSlider.maxValue = playerHp;
        playerHpSlider.value = hp;

    }

    private void Attack()
    {
        LevelManager.showCurrentPlayerToPlay = true;
        SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE);
    }
     
}
