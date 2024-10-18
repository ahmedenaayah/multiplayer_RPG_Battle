using UnityEngine;
using UnityEngine.UI;

namespace Ares.Examples
{

    /// <summary>Represents a reward profile.</summary>
    /// <remarks>A reward profile is a MonoBehaviour that contains information about a reward.</remarks>

    public class RewardProfile : MonoBehaviour
    {
        public Text xpText;
        public Text levelText;
        [SerializeField] private Button swapHeroProfileButton;
        public RawImage image;
        public Text nameText;
        [Space]
        public GameObject alreadyInBattle;
        public GameObject notAvailable;
        public GameObject noHealth;
        public Material noHealth_Material;
        [Space]
        public Image hpBar;
        public Image igBar;

        public bool hasNoHealth;
        public bool isHeroAvailable;
        public int heroId;
        public int index;

        public Button SwapHeroProfileButton => swapHeroProfileButton;

        /// <summary>Sets the values of the health and IG bars for a hero.</summary>
        /// <remarks>
        /// The health bar is filled according to the current health of the hero, while the IG bar is filled according to the current IG power of the hero.
        /// If the hero has no health left, the "noHealth" game object is activated, while the "alreadyInBattle" and "notAvailable" game objects are deactivated.
        /// </remarks>
        public void SetBars()
        {
            float health = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);
            int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);
            var t = (float)health / maxHP;
            hpBar.fillAmount = t;

            float ig = PlayerPrefsConfiguration.GetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);
            var time = (float)ig / 100;// PlayerPrefsConfiguration.max(PlayerPrefsConfiguration.currentPlayerId, heroId); ;
            igBar.fillAmount = time;

            if (health <= 0)
            {
                alreadyInBattle.SetActive(false);
                notAvailable.SetActive(false);
                noHealth.SetActive(true);
            }
            else
            {
                noHealth.SetActive(false);
            }
        }
    }
}
