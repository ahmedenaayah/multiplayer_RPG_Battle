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
            var mapAccomplished = PlayerPrefsConfiguration.HasWorldAccomplished(map.mapID-1);
          // Debug.Log(mapAccomplished+"  map acc "+ unlockNewMap+"  current map "+ hasCurrentPlayingMapUnlocked);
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
                    map.LockMap();
                    //map.UnlockMap();
                }
            }
        }

        if(unlockNewMap)
        {
            // Do Animation for new map unlock
            var currentMapIndex = PlayerPrefsConfiguration.GetCurrentWorldID()-1;
            if (currentMapIndex< mapReferences.Length)
            {
                var newMap = mapReferences[currentMapIndex];
                newMap.UnlockMap();
                PlayerPrefsConfiguration.NewMapUnlockStatus(false);
            }
        }

    }
    public class MapReference
    {
        public int mapID;
        public Button maSelectButton;
        public GameObject mapLockGameObject;
        public Image windowImage;
        public Image characterFrameImage;
        public GameObject mapUnlockParticleEffectGameObject;
        public GameObject accomplished;

        public MapReference(int mapID, Button maSelectButton, GameObject mapLockGameObject, Image windowImage,
            Image characterFrameImage, GameObject mapUnlockParticleEffectGameObject,
            GameObject accomplished)
        {
            this.mapID = mapID;
            this.maSelectButton = maSelectButton;
            this.mapLockGameObject = mapLockGameObject;
            this.windowImage = windowImage;
            this.characterFrameImage = characterFrameImage;
            this.mapUnlockParticleEffectGameObject = mapUnlockParticleEffectGameObject;
            this.accomplished = accomplished;
        }

        public void LockMap()
        {
            maSelectButton.interactable = false;
            mapLockGameObject.SetActive(true);
            mapUnlockParticleEffectGameObject.SetActive(false);
            accomplished.SetActive(false);

        }
        public void UnlockMap()
        {
            maSelectButton.interactable = true;
            mapLockGameObject.SetActive(false);
            mapUnlockParticleEffectGameObject.SetActive(true);
            accomplished.SetActive(false);
        }
        public void SetMapAccomplished()
        {
            maSelectButton.interactable = true;
            mapLockGameObject.SetActive(false);
            mapUnlockParticleEffectGameObject.SetActive(true);
            accomplished.SetActive(true);
        }
    }
}
