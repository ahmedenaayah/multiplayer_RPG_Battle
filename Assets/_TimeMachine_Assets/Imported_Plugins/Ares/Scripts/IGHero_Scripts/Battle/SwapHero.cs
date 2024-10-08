using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

namespace Ares.Examples
{    
    public class SwapHero : MonoBehaviour
    {
        [SerializeField] private int heroId;
        [SerializeField] private TMP_Text heroName;
        [SerializeField] private Image heroImage;
        [SerializeField] private Image heroClassImage;
        [SerializeField] public Slider healthBarSlider;
        [SerializeField] public TMP_Text healthSliderText;
        [Header("Hero Specific Fields")]
        [SerializeField] public TMP_Text lvlText;
        [SerializeField] public TMP_Text xpText;
        //public TMP_Text previousXpThresholdText;
        //public TMP_Text nextXpThresholdText;
        [SerializeField] public Slider xpSlider;


        public ActorTypeMap.ActorType heroClass;

        [Space]

        public Sprite HealerIcon;
        public Sprite HealerBG;

        public Sprite MageIcon;
        public Sprite MageBG;

        public Sprite WarriorIcon;
        public Sprite WarriorBG;

        [Space]

        public Image OuterFrameOutline;
        public Image OuterFrameOutlineOuterMost;
        public Image ActorImageOutline;
        public Image ActorImageOutline1;
        public Image ActorImageOutline2;
        public Image ActorClassOutline;
        public Image LevelOutline1;
        public Image BGImage;
        public Image BGImageBackground;

        [Space]

        [SerializeField] private Slider hpSlider;
        [SerializeField] private TMP_Text hpText;

        [SerializeField] private TMP_Text heroDescription;

        [Space]

        [SerializeField] private TMP_Text attack;
        [SerializeField] private TMP_Text defence;
        [SerializeField] private TMP_Text speed;

        [Space]
        [Header("Hero Specific Fields")]
       
        public Color healerColorsForOuterOutlines1;
        public Color healerColorsForOuterOutlines2;
        public Color healerColorsForActorImageOutlines1;
        public Color healerColorsForActorImageOutlines2;
        public Color healerColorsForActorImageOutlines3;

        public Color mageColorsForOuterOutlines1;
        public Color mageColorsForOuterOutlines2;
        public Color mageColorsForActorImageOutlines1;
        public Color mageColorsForActorImageOutlines2;
        public Color mageColorsForActorImageOutlines3;

        public Color warriorColorsForOuterOutlines1;
        public Color warriorColorsForOuterOutlines2;
        public Color warriorColorsForActorImageOutlines1;
        public Color warriorColorsForActorImageOutlines2;
        public Color warriorColorsForActorImageOutlines3;
        Color colorsForOuterOutlines1;
        Color colorsForOuterOutlines2;
        Color colorsForActorImageOutlines1;
        Color colorsForActorImageOutlines2;
        Color colorsForActorImageOutlines3;

        private int health;
        private int maxHealth = 100;
        private int xp;
        private int previousXpThreshold;
        private int nextXpThreshold;
        private float animationDuration = 1.5f;
        public int HeroId => heroId;

        [SerializeField] private Button swapHeroProfileButton;
        public Button SwapHeroProfileButton => swapHeroProfileButton;

        public bool isHeroAvailable;

        private void OnEnable()
        {
            SetHpBarProgress();
        }
        public void SetHeroData(Character hero)
        {
            heroId = hero.heroId;
            heroName.text = hero.characterName;
            heroImage.sprite = hero.icon;
            heroClass = hero.actor_Type;
            SetHpBarProgress();
            UpdateOutlines();
            heroDescription.text = hero.abilitiesDescription;

            attack.text = PlayerPrefsConfiguration.GetAttackStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
            defence.text = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
            speed.text = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();



            int currentXP = PlayerPrefsConfiguration.GetCurrentXpOfHero(PlayerPrefsConfiguration.currentPlayerId, hero.heroId);
            int nextXP = PlayerPrefsConfiguration.GetNextXpThresholdOfHero(PlayerPrefsConfiguration.currentPlayerId, hero.heroId);
            int previousXP=PlayerPrefsConfiguration.GetPreviousXpThresholdOfHero(PlayerPrefsConfiguration.currentPlayerId, hero.heroId);

            xpSlider.transform.parent.gameObject.SetActive(true);
            xpText.text =""+currentXP+"/"+nextXP ;
            //previousXpThresholdText.text = "0";
            //nextXpThresholdText.text = "0";
            xpSlider.minValue = previousXP;
            xpSlider.value = currentXP;//(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold);
            xpSlider.maxValue = nextXP;

            lvlText.text = PlayerPrefsConfiguration.GetHeroUpgradeLevel(PlayerPrefsConfiguration.currentPlayerId, hero.heroId).ToString(); ;
        }

        //This Function is Only used to set villain data on actor info cards
        public void SetVillainData(VillainCharacter villain)
        {
            heroId = villain.villainId;
            heroName.text = villain.villainName;
            heroImage.sprite = villain.icon;
            heroClass = villain.actor_Type;
            SetHpBarProgress();
            UpdateOutlines();
            heroDescription.text = villain.abilityDescription;

            attack.text = PlayerPrefsConfiguration.GetAttackStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
            defence.text = PlayerPrefsConfiguration.GetDefenceStrengthOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
            speed.text = PlayerPrefsConfiguration.GetCurrentSpeedOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId).ToString();
        }


        public void SetHpBarProgress()
        {
            float health = PlayerPrefsConfiguration.GetCurrentHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);
            int maxHP = PlayerPrefsConfiguration.GetCurrentMaxHpOfHero(PlayerPrefsConfiguration.currentPlayerId, heroId);

            var t = (float)health / maxHP;
            hpSlider.value = t;
            hpText.text = (int)health + "/" + maxHP;

        }
        

        void StartSliderAnimations()
        {
            StartCoroutine(AnimateSlider(healthBarSlider, (float)health / maxHealth));
            StartCoroutine(AnimateSlider(xpSlider, (float)(xp - previousXpThreshold) / (nextXpThreshold - previousXpThreshold)));
        }

        IEnumerator AnimateSlider(Slider slider, float targetValue)
        {
            float currentValue = slider.value;
            float elapsedTime = 0f;
            while (elapsedTime < animationDuration)
            {
                elapsedTime += Time.deltaTime;
                slider.value = Mathf.Lerp(currentValue, targetValue, elapsedTime / animationDuration);
                yield return null;
            }
            slider.value = targetValue; // Ensure it ends exactly at the target value
        }
        void UpdateOutlines()
        {
            // colorsForOuterOutlines1 = new Color(198E1C);  // Red



            if (heroClass == ActorTypeMap.ActorType.Healer)
            {
                colorsForOuterOutlines1 = healerColorsForOuterOutlines1;
                colorsForOuterOutlines2 = healerColorsForOuterOutlines2;
                colorsForActorImageOutlines1 = healerColorsForActorImageOutlines1;
                colorsForActorImageOutlines2 = healerColorsForActorImageOutlines2;
                colorsForActorImageOutlines3 = healerColorsForActorImageOutlines3;

                heroClassImage.sprite = HealerIcon;
                BGImage.sprite = HealerBG;
            }
            if (heroClass == ActorTypeMap.ActorType.Mage)
            {
                colorsForOuterOutlines1 = mageColorsForOuterOutlines1;
                colorsForOuterOutlines2 = mageColorsForOuterOutlines2;
                colorsForActorImageOutlines1 = mageColorsForActorImageOutlines1;
                colorsForActorImageOutlines2 = mageColorsForActorImageOutlines2;
                colorsForActorImageOutlines3 = mageColorsForActorImageOutlines3;

                heroClassImage.sprite = MageIcon;
                BGImage.sprite = MageBG;
            }
            if (heroClass == ActorTypeMap.ActorType.Warrior)
            {
                colorsForOuterOutlines1 = warriorColorsForOuterOutlines1;
                colorsForOuterOutlines2 = warriorColorsForOuterOutlines2;
                colorsForActorImageOutlines1 = warriorColorsForActorImageOutlines1;
                colorsForActorImageOutlines2 = warriorColorsForActorImageOutlines2;
                colorsForActorImageOutlines3 = warriorColorsForActorImageOutlines3;

                heroClassImage.sprite = WarriorIcon;
                BGImage.sprite = WarriorBG;
            }

            if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines1.ToHexString(), out colorsForOuterOutlines1))
            {
               // Debug.Log("Color parsed successfully!");
            }
            else
            {
                Debug.Log("Failed to parse color.");
            }


            if (ColorUtility.TryParseHtmlString(colorsForOuterOutlines2.ToHexString(), out colorsForOuterOutlines2))
            {
//               // Debug.Log("Color parsed successfully!");
            }
            else
            {
             //   Debug.Log("Failed to parse color.");
            }


            if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines1.ToHexString(), out colorsForActorImageOutlines1))
            {
//               // Debug.Log("Color parsed successfully!");
            }
            else
            {
             //   Debug.Log("Failed to parse color.");
            }



            if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines2.ToHexString(), out colorsForActorImageOutlines2))
            {
              // // Debug.Log("Color parsed successfully!");
            }
            else
            {
             //   Debug.Log("Failed to parse color.");
            }



            if (ColorUtility.TryParseHtmlString(colorsForActorImageOutlines3.ToHexString(), out colorsForActorImageOutlines3))
            {
              // // Debug.Log("Color parsed successfully!");
            }
            else
            {
             //   Debug.Log("Failed to parse color.");
            }


            if (OuterFrameOutline != null)
            {
                OuterFrameOutline.color = colorsForOuterOutlines1;
   //             Debug.Log("OuterFrameOutline color set to " + colorsForOuterOutlines1);
            }
            else
            {
                Debug.Log("OuterFrameOutline is null");
            }

            if (OuterFrameOutlineOuterMost != null)
            {
                OuterFrameOutlineOuterMost.color = colorsForOuterOutlines2;
//                Debug.Log("OuterFrameOutlineOuterMost color set to " + colorsForOuterOutlines2);
            }
            else
            {
                Debug.Log("OuterFrameOutlineOuterMost is null");
            }

            if (ActorImageOutline != null)
            {
                ActorImageOutline.color = colorsForActorImageOutlines1;
//                Debug.Log("ActorImageOutline color set to " + colorsForActorImageOutlines1);
            }
            else
            {
                Debug.Log("ActorImageOutline is null");
            }

            if (ActorImageOutline1 != null)
            {
                ActorImageOutline1.color = colorsForActorImageOutlines2;
             //   Debug.Log("ActorImageOutline1 color set to " + colorsForActorImageOutlines2);
            }
            else
            {
                Debug.Log("ActorImageOutline1 is null");
            }

            if (ActorImageOutline2 != null)
            {
                ActorImageOutline2.color = colorsForActorImageOutlines3;
           //     Debug.Log("ActorImageOutline2 color set to " + colorsForActorImageOutlines3);
            }
            else
            {
                Debug.Log("ActorImageOutline2 is null");
            }

            if (ActorClassOutline != null)
            {
                ActorClassOutline.color = colorsForActorImageOutlines1;
         //       Debug.Log("ActorClassOutline color set to " + colorsForActorImageOutlines1);
            }
            else
            {
                Debug.Log("ActorClassOutline is null");
            }

            if (LevelOutline1 != null)
            {
                LevelOutline1.color = colorsForActorImageOutlines1;
            //    Debug.Log("LevelOutline1 color set to " + colorsForActorImageOutlines1);
            }
            else
            {
                Debug.Log("LevelOutline1 is null");
            }

            // Add other outlines as necessary
        }
    }
}
