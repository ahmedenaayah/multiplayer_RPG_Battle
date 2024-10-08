using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Ares.Examples;
/// <summary>
/// this class is only for testing purpose
/// </summary>
public class HeroCodexPanel : MonoBehaviour
{
    public TextMeshProUGUI minionSpawnChanceText;

    public TextMeshProUGUI attackFormulas;
    public Image actorIcon;
  //  public Image attackerTypeImage;
   // public TextMeshProUGUI attackerTypeInfoText;
    //[Space]
    //public Image[] targetTypeImage_1;
    //public TextMeshProUGUI[] targetTypeInfoText_1;
    //public TextMeshProUGUI[] targetDamageText_1;
    //[Space]
    //public Image targetTypeImage_2;
    //public TextMeshProUGUI targetTypeInfoText_2;
    //public TextMeshProUGUI targetDamageText_2;
    //[Space]
    //public Image targetTypeImage_3;
    //public TextMeshProUGUI targetTypeInfoText_3;
    //public TextMeshProUGUI targetDamageText_3;
    [Space]
    [Space]
    public TMPro.TextMeshProUGUI debugText;

    public Text levelText;
    public Text xpText;


    public Text idText;
    public Text nameText;
    public Text classText;
    public Text hpText;
    public Text attackText;
    public Text defenceText;
    public Text speedText;
    public Text IGText;
    public Text specialAttackName;
    public Text specialAttackDescription;
    public Text hitChance_Text;

    public Slider hpSlider;
    public Slider defenceSlider;
    public Slider attackSlider;

    public Ares.Examples.ActorComponentHolder actorComponentHolder;
    public bool setSlider = false;

    public void ClosePanel()
    {
        actorComponentHolder = null;
        setSlider = false;

        GameManager.Instance.heroCodexPanel.hpSlider.value = 3;
        GameManager.Instance.heroCodexPanel.hpSlider.maxValue = 1000;
    }
    public void UpDateHp()
    {
        if (!setSlider)
        {
            return;
        }

        actorComponentHolder.actor.ChangeHp((int)hpSlider.value);
        hpText.text = "HP Current = " + actorComponentHolder.actor.HP.ToString() + "  MAX = " + actorComponentHolder.actor.MaxHP.ToString();
    }
    public void UpDateDefence()
    {
        if (!setSlider)
        {
            return;
        }

        actorComponentHolder.actor.Stats["defense"].baseValue = (int)defenceSlider.value;
        defenceText.text = "Defense  -  " + actorComponentHolder.actor.Stats["defense"].baseValue.ToString();
    }
    public void UpDateAttack()
    {
        if (!setSlider)
        {
            return;
        }

        actorComponentHolder.actor.Stats["attack"].baseValue = (int)attackSlider.value;
        attackText.text = "Attack -  " + actorComponentHolder.actor.Stats["attack"].baseValue.ToString();
    }
}
