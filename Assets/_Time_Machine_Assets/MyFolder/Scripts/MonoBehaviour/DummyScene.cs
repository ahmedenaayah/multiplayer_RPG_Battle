
//using System.Security.Cryptography;
//using TMPro;
//using UnityEditor;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//public class DummyScene : MonoBehaviour
//{

//    [SerializeField] private World world_data;
//    [SerializeField] private HeroesData hero_data;
//    [SerializeField] private PlayerData player_data;

//    [SerializeField] private GameObject StatEnahncerPopup_1;
//    [SerializeField] private GameObject ConsumablePopup_1;
//    [SerializeField] private GameObject CoinsPopup_1;
//    [SerializeField] private GameObject GemsPopup_1;
//    [SerializeField] private GameObject HeroPopup_1;

//    [Space]

//    [SerializeField] private GameObject StatEnahncerPopup_2;
//    [SerializeField] private GameObject ConsumablePopup_2;
//    [SerializeField] private GameObject CoinsPopup_2;
//    [SerializeField] private GameObject GemsPopup_2;
//    [SerializeField] private GameObject HeroPopup_2;

//    [Space]

//    [SerializeField] private GameObject hero_window;

//    private Battle battle;
//    private void Awake()
//    {
//        GetBattleInfo();

//        if (PlayerPrefsConfiguration.Get_IsMapToBattle() == true)
//        {
//            DisplayPopup_1(battle.rewardItem);
//        }
//        else if (PlayerPrefsConfiguration.Get_IsMapToBattle() == false)
//        {
//            DisplayPopup_2(battle.rewardItem);
//        }
//    }
//    //    public void BattleWon()
//    //    { 
//    //        ButtonsPanel.SetActive(false);
//    //        DisplayPopup(battle.rewardItem);
//    //        if (PlayerPrefsInfo.IsBossBattle_Get() == false)
//    //        {
//    //            Continue.SetActive(true);
//    //        }

//    //        PlayerPrefs.SetInt("RespawningTransformIndex", PlayerPrefs.GetInt("BattleIndex"));
//    //    }

//    //    public void BattleLost()
//    //    {
//    //        ButtonsPanel.SetActive(false);
//    //        TryAgainPopup.SetActive(true);
//    //        Continue.SetActive(true);
//    //    }
//    //    public void ContinueButton_1()
//    //    {
//    //        SceneManager.LoadScene(PlayerPrefs.GetString("CurrentScene"));
//    //        PlayerPrefs.SetInt("transition", 2);
//    //    }
//    //    public void ContinueButton_2()
//    //    {
//    //        SceneManager.LoadScene(Strings.MAIN_SCENE);
//    //        player_data.levelsCompleted = player_data.levelsCompleted + 1;

//    //#if UNITY_EDITOR
//    //        EditorUtility.SetDirty(player_data);
//    //#endif

//    //    }

//    private void DisplayPopup_1(Battle.RewardItem rewardItem)
//    {
//        switch (rewardItem)
//        {
//            case Battle.RewardItem.StatEnhancer:


//                var Stat_fields = StatEnahncerPopup_1.GetComponentsInChildren<ReferenceHolder>();
//                foreach (ReferenceHolder r in Stat_fields)
//                {
//                    if (r.identity == global::ReferenceHolder.Identity.iconImage)
//                    {
//                        var image = r.gameObject.GetComponent<Image>();
//                        var itemIcon = battle.statEnhancerItem.itemIcon;
//                        image.sprite = itemIcon;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textName)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var itemName = battle.statEnhancerItem.itemName;
//                        Text.text = "<size=35><color=" + "yellow>" + itemName;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textValue)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var itemDescription = battle.statEnhancerItem.description;
//                        Text.text = itemDescription;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.HeroImage)
//                    {
//                        foreach (Character c in hero_data.data)
//                        {
//                            foreach (StatEnhancerItem s in c.enchancerItems)
//                            {
//                                if (s == battle.statEnhancerItem)
//                                {
//                                    var Window = Instantiate(hero_window, r.gameObject.transform);
//                                    var image = Window.GetComponentInChildren<Image>();
//                                    image.sprite = c.icon;
//                                }
//                            }
//                        }

//                    }
//                }
//                StatEnahncerPopup_1.SetActive(true);
                
//                break;

//            case Battle.RewardItem.consumable:

//                Debug.Log("case : 2");

//                var Con_fields = ConsumablePopup_1.GetComponentsInChildren<ReferenceHolder>();
//                foreach (ReferenceHolder r in Con_fields)
//                {
//                    if (r.identity == global::ReferenceHolder.Identity.iconImage)
//                    {
//                        var image = r.gameObject.GetComponent<Image>();
//                        var sprite = battle.consumable_Item.itemIcon;
//                        image.sprite = sprite;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textName)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var itemName = battle.consumable_Item.itemName;
//                        Text.text = "<size=35><color=" + "yellow>" + itemName;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textValue)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var description = battle.consumable_Item.description;
//                        Text.text = description;
//                    }
//                }

//                ConsumablePopup_1.SetActive(true);
                
//                break;

//            case Battle.RewardItem.Coins:

//                var TextCoins = CoinsPopup_1.GetComponentInChildren<ReferenceHolder>().gameObject.GetComponent<TMP_Text>();
//                var CoinsValue = battle.coins;
//                TextCoins.text = "<size=45>" + CoinsValue.ToString() + " gold coins";

//                CoinsPopup_1.SetActive(true);
                
//                break;

//            case Battle.RewardItem.Gems:

//                var TextGems = GemsPopup_1.GetComponentInChildren<ReferenceHolder>().gameObject.GetComponent<TMP_Text>();
//                var GemsValue = battle.coins;
//                TextGems.text = "<size=45>" + GemsValue.ToString() + " Diamonds";

//                GemsPopup_1.SetActive(true);
                
//                break;

//            case Battle.RewardItem.Hero:

//                var fields = HeroPopup_1.GetComponentsInChildren<ReferenceHolder>();
//                foreach (ReferenceHolder r in fields)
//                {
//                    if (r.identity == global::ReferenceHolder.Identity.HeroImage)
//                    {
//                        var image = r.gameObject.GetComponent<Image>();
//                        var sprite = world_data.worlds[PlayerPrefsConfiguration.GetCurrentWorldIndex()].windowImage;
//                        image.sprite = sprite;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textName)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var text = "<size=50>" + world_data.worlds[PlayerPrefsConfiguration.GetCurrentWorldIndex()].HeroName;
//                        Text.text = text;
//                    }
//                }
//                HeroPopup_1.SetActive(true);

//                break;
//        }

//    }

//    private void DisplayPopup_2(Battle.RewardItem rewardItem)
//    {
//        switch (rewardItem)
//        {
//            case Battle.RewardItem.StatEnhancer:

//                var Stat_fields = StatEnahncerPopup_2.GetComponentsInChildren<ReferenceHolder>();
//                foreach (ReferenceHolder r in Stat_fields)
//                {
//                    if (r.identity == global::ReferenceHolder.Identity.iconImage)
//                    {
//                        var image = r.gameObject.GetComponent<Image>();
//                        var itemIcon = battle.statEnhancerItem.itemIcon;
//                        image.sprite = itemIcon;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textName)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var itemName = battle.statEnhancerItem.itemName;
//                        Text.text = "You've unlocked " + "<size=35><color=" + "yellow>" + itemName;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textValue)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var itemDescription = battle.statEnhancerItem.description;
//                        Text.text = itemDescription;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.HeroImage)
//                    {
//                        foreach (Character c in hero_data.data)
//                        {
//                            foreach (StatEnhancerItem s in c.enchancerItems)
//                            {
//                                if (s == battle.statEnhancerItem)
//                                {
//                                    var Window = Instantiate(hero_window, r.gameObject.transform);
//                                    var image = Window.GetComponentInChildren<Image>();
//                                    image.sprite = c.icon;
//                                }
//                            }
//                        }

//                    }
//                }
//                StatEnahncerPopup_2.SetActive(true);
//                battle.statEnhancerItem.isGrayOut = false;

//#if UNITY_EDITOR

//                EditorUtility.SetDirty(battle.statEnhancerItem);
//#endif
//                break;

//            case Battle.RewardItem.consumable:

//                Debug.Log("case : 2");

//                var Con_fields = ConsumablePopup_2.GetComponentsInChildren<ReferenceHolder>();
//                foreach (ReferenceHolder r in Con_fields)
//                {
//                    if (r.identity == global::ReferenceHolder.Identity.iconImage)
//                    {
//                        var image = r.gameObject.GetComponent<Image>();
//                        var sprite = battle.consumable_Item.itemIcon;
//                        image.sprite = sprite;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textName)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var itemName = battle.consumable_Item.itemName;
//                        Text.text = "You've unlocked " + "<size=35><color=" + "yellow>" + itemName;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textValue)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var description = battle.consumable_Item.description;
//                        Text.text = description;
//                    }
//                }

//                ConsumablePopup_2.SetActive(true);
//                battle.consumable_Item.available++;

//#if UNITY_EDITOR

//                EditorUtility.SetDirty(battle.consumable_Item);
//#endif
//                break;

//            case Battle.RewardItem.Coins:

//                Debug.Log("case : 3");

//                var TextCoins = CoinsPopup_2.GetComponentInChildren<ReferenceHolder>().gameObject.GetComponent<TMP_Text>();
//                var CoinsValue = battle.coins;
//                TextCoins.text = "You've collected <size=45>" + CoinsValue.ToString() + " gold coins";

//                CoinsPopup_2.SetActive(true);
//                player_data.coins += CoinsValue;

//#if UNITY_EDITOR

//                EditorUtility.SetDirty(player_data);
//#endif
//                break;

//            case Battle.RewardItem.Gems:

//                Debug.Log("case : 4");

//                var TextGems = GemsPopup_2.GetComponentInChildren<ReferenceHolder>().gameObject.GetComponent<TMP_Text>();
//                var GemsValue = battle.coins;
//                TextGems.text = "You've collected <size=45>" + GemsValue.ToString() + " Diamonds";

//                GemsPopup_2.SetActive(true);
//                player_data.gems += GemsValue;

//#if UNITY_EDITOR

//                EditorUtility.SetDirty(player_data);
//#endif
//                break;

//            case Battle.RewardItem.Hero:

//                Debug.Log("case : 5");

//                var fields = HeroPopup_2.GetComponentsInChildren<ReferenceHolder>();
//                foreach (ReferenceHolder r in fields)
//                {
//                    if (r.identity == global::ReferenceHolder.Identity.HeroImage)
//                    {
//                        var image = r.gameObject.GetComponent<Image>();
//                        var sprite = world_data.worlds[PlayerPrefs.GetInt("CurrentWorld")].windowImage;
//                        image.sprite = sprite;
//                    }
//                    if (r.identity == global::ReferenceHolder.Identity.textName)
//                    {
//                        var Text = r.gameObject.GetComponent<TMP_Text>();
//                        var text = "You've Unlocked <size=50>" + world_data.worlds[PlayerPrefs.GetInt("CurrentWorld")].HeroName;
//                        Text.text = text;
//                    }
//                }
//                HeroPopup_2.SetActive(true);

//                var nextLevel = PlayerPrefs.GetInt("CurrentWorld") + 1;
              

//                break;
//        }
//        battle.isBattleCompleted = true;

//#if UNITY_EDITOR
//        EditorUtility.SetDirty(world_data);
//#endif

//    }

//    private void GetBattleInfo()
//    {
//        if (PlayerPrefsConfiguration.Get_IsBossBattle() == false)
//        {
//            battle = world_data.worlds[PlayerPrefsConfiguration.GetCurrentWorldIndex()].Battles[PlayerPrefsConfiguration.GetCurrentBattleIndex()];
//        }
//        else if (PlayerPrefsConfiguration.Get_IsBossBattle() == true)
//        {
//            battle = world_data.worlds[PlayerPrefsConfiguration.GetCurrentWorldIndex()].BossBattle;
//        }
//    }

//    public void PlayButton()
//    {
//        SceneManager.LoadScene(Strings.BATTLE_SCENE);
//    }
//}
