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
    [SerializeField] private AudioSource attackAudioSource;
    [SerializeField] private AudioSource continueButtonAudioSource;

    [SerializeField] private GameObject eventSystemObject;
    [SerializeField] private GameObject popupUI;
    [SerializeField] private Button continueButton;

    [SerializeField] private GameObject heroBossParent;

    void Start()
    {
        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(Attack);

        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(LoadWorlds);

        var bossHp = villainData.Data[0].maxHP;
        bossHpText.text = bossHp.ToString() + " / " + bossHp.ToString();

        var playerHp = bossHp - Random.Range(1000, 1500);
        var currentHp = playerHp - Random.Range(200, 500);
        playerHpText.text = currentHp.ToString() + " / " + playerHp.ToString();

        playerHpSlider.maxValue = playerHp;
        playerHpSlider.value = currentHp;

        popupUI.SetActive(false);
        heroBossParent.SetActive(true);

    }

    private void Attack()
    {
        attackButton.gameObject.SetActive(false);   
        attackAudioSource.Play();

        popupUI.SetActive(true);
        heroBossParent.SetActive(false);

        iTween.ScaleTo(continueButton.gameObject, iTween.Hash(
    "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
    "time", 0.5f,
    "easeType", iTween.EaseType.easeInOutSine,
    "loopType", iTween.LoopType.pingPong
));
    }
    private void LoadWorlds()
    {
        continueButtonAudioSource.Play();
        LevelManager.showCurrentPlayerToPlay = true;
        SceneLoader.Instance.LoadScene(Strings.MAIN_SCENE);
    }
     
}
