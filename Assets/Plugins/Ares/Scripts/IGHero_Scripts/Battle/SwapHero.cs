using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
namespace Ares.Examples
{
    /// <summary>
    /// holds swap hero informaion
    /// </summary>
    public class SwapHero : MonoBehaviour
    {
        public TMP_Text heroName;
        public Image heroImage;

        [Space]

        public Slider hpSlider;
        public TMP_Text hpText;

        public TMP_Text heroDescription;

        [Space]

        public TMP_Text attack;
        public TMP_Text defence;
        public TMP_Text speed;

        [Space]

        public int heroId;
        public int index;

        [SerializeField] private Button swapHeroProfileButton;
        public Button SwapHeroProfileButton => swapHeroProfileButton;

        //[SerializeField] public Image actorTypeImage;
        //[SerializeField] public Image healerImage;

        //[SerializeField] private GameObject barBackground;
        //[SerializeField] private GameObject hpImage;
        //[SerializeField] private GameObject igImage;
        //public GameObject highLightImage;

        //public GameObject alreadyInBattle;
        //public GameObject notAvailable;
        //public GameObject noHealth;
        //public Material noHealth_Material;

        //public Image hpBar;
        //public Image igBar;

        //public bool hasNoHealth;
        public bool isHeroAvailable;




        /// <summary>Sets the values of the health and IG bars for a hero.</summary>
        /// <remarks>
        /// The health bar is filled based on the current health of the hero, while the IG bar is filled based on the current IG power of the hero.
        /// If the hero's health is zero or less, the "alreadyInBattle" object is hidden and the "noHealth" object is shown.
        /// </remarks>
        public void SetBars()
        {
            SetHpIgBarProgress();
            float health = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId, true);

            if (health <= 0)
            {
                //alreadyInBattle.SetActive(false);
                //noHealth.SetActive(true);
                gameObject.SetActive(false);
                print("actor idied in battle");

            }
            else
            {
                //noHealth.SetActive(false);
            }
        }

        /// <summary>Sets the progress of the health and IG bars based on the current health and IG power of the hero.</summary>
        /// <remarks>
        /// The progress of the health bar is set based on the current health of the hero, while the progress of the IG bar is set based on the current IG power of the hero.
        /// </remarks>
        public void SetHpIgBarProgress()
        {
            float health = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId, true);
            int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);

           // print(heroId+" id " +health+ "  hp  "+maxHP);
            var t = (float)health / maxHP;
            hpSlider.value = t;
            hpText.text = (int)health + "/" + maxHP;

            //float ig = PlayerPrefsConfiguration.GetIgPowerOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId, true);
            //var time = (float)ig / PlayerPrefsConfiguration.GetMaxIgOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);
            //igBar.fillAmount = time;
        }

        /// <summary>Enables or disables the HP and IG images and the bar background.</summary>
        /// <param name="enable">True to enable the images and background, false to disable them.</param>
        public void HpIgImageEnable(bool enable)
        {
            //hpImage.SetActive(enable);
            //igImage.SetActive(false);

            //barBackground.SetActive(enable);

            //if (enable)
            //{
            //    SetHpIgBarProgress();
            //}
        }

       
    }
}
