using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
namespace Ares.Examples
{    
    public class SwapHero : MonoBehaviour
    {
        [SerializeField] private TMP_Text heroName;
        [SerializeField] private Image heroImage;

        [Space]

        [SerializeField] private Slider hpSlider;
        [SerializeField] private TMP_Text hpText;

        [SerializeField] private TMP_Text heroDescription;

        [Space]

        [SerializeField] private TMP_Text attack;
        [SerializeField] private TMP_Text defence;
        [SerializeField] private TMP_Text speed;

        [Space]

        [SerializeField] private int heroId;

        public int HeroId => heroId;

        [SerializeField] private Button swapHeroProfileButton;
        public Button SwapHeroProfileButton => swapHeroProfileButton;

        public bool isHeroAvailable;

        public void SetHeroData(Character hero)
        {
            heroId = hero.heroId;
            heroName.text = hero.characterName;
            heroImage.sprite = hero.icon;
            SetHpBarProgress();
            heroDescription.text = hero.abilitiesDescription;

            attack.text = PlayerPrefsConfiguration.GetAttackStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
            defence.text = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
            speed.text = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
        }


        public void SetHpBarProgress()
        {
            float health = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId, true);
            int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);

            var t = (float)health / maxHP;
            hpSlider.value = t;
            hpText.text = (int)health + "/" + maxHP;

        }
    }
}
