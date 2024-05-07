using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapMaintainer  
{
    public MapReference[] mapReferences;

    public void SetMapStatus()
    {
        var hasCurrentPlayingMapUnlocked = false;
        var unlockNewMap = PlayerPrefsConfiguration.HasNewMapUnlocked();
        foreach(var map in mapReferences)
        {
            var mapAccomplished = PlayerPrefsConfiguration.HasWorldAccomplished(map.mapID);
//            Debug.Log(mapAccomplished+"  map acc "+ unlockNewMap+"  current map "+ hasCurrentPlayingMapUnlocked);
            if(mapAccomplished)
            {
                // Unlock all Accomplished Maps
                map.SetMapAccomplished();
            }
            else
            {

                if (hasCurrentPlayingMapUnlocked == false && unlockNewMap == false)
                {
                    hasCurrentPlayingMapUnlocked = true;
                    // Unlock Current Playing Map
                    map.UnlockMap();
                }
                else
                {
                    // Lock Remaining Maps
                    //map.LockMap();
                    map.UnlockMap();
                }
            }
        }

        if(unlockNewMap)
        {
            // Do Animation for new map unlock
            var currentMapIndex = PlayerPrefsConfiguration.GetCurrentWorldID()-1;
            var newMap = mapReferences[currentMapIndex];
            newMap.UnlockMap();
            PlayerPrefsConfiguration.NewMapUnlockStatus(false);

        }

    }
    public class MapReference
    {
        public int mapID;
        public Button maSelectButton;
        public GameObject mapLockGameObject;
        public Image windowImage;
        public Image characterFrameImage;
        public Sprite mapUnlockSprite;
        public GameObject mapUnlockParticleEffectGameObject;
        public Material mapLockMaterial;
        public GameObject accomplished;

        public MapReference(int mapID, Button maSelectButton, GameObject mapLockGameObject, Image windowImage,
            Image characterFrameImage, Sprite mapUnlockSprite, GameObject mapUnlockParticleEffectGameObject,
            Material mapLockMaterial,GameObject accomplished)
        {
            this.mapID = mapID;
            this.maSelectButton = maSelectButton;
            this.mapLockGameObject = mapLockGameObject;
            this.windowImage = windowImage;
            this.characterFrameImage = characterFrameImage;
            this.mapUnlockSprite = mapUnlockSprite;
            this.mapUnlockParticleEffectGameObject = mapUnlockParticleEffectGameObject;
            this.mapLockMaterial = mapLockMaterial;
            this.accomplished = accomplished;
        }

        public void LockMap()
        {
            maSelectButton.interactable = false;
            mapLockGameObject.SetActive(true);
            characterFrameImage.sprite = mapUnlockSprite;
            mapUnlockParticleEffectGameObject.SetActive(false);
            accomplished.SetActive(false);

        }
        public void UnlockMap()
        {
            maSelectButton.interactable = true;
            mapLockGameObject.SetActive(false);
            characterFrameImage.sprite = mapUnlockSprite;
            mapUnlockParticleEffectGameObject.SetActive(true);
            accomplished.SetActive(false);
        }
        public void SetMapAccomplished()
        {
            maSelectButton.interactable = false;
            mapLockGameObject.SetActive(false);
            characterFrameImage.sprite = mapUnlockSprite;
            mapUnlockParticleEffectGameObject.SetActive(true);
            accomplished.SetActive(true);
        }
    }
}
