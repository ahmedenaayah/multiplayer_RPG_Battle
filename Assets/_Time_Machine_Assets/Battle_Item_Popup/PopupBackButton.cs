using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ares.Examples;

public class PopupBackButton : MonoBehaviour
{
    public ItemProfile itemProfile;

    public void back_Button()
    {
        itemProfile.item_Popup_Hide();
    }
}
