using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public static class ScreenFlowManager
{
    // Static method to set up the screen
    public static void SetScreen(ScreenFlowConfig screenConfig)
    {
#if UNITY_IOS || UNITY_ANDROID || UNITY_EDITOR
        return;

#endif
        if(screenConfig == null || screenConfig.navigationElements.Count == 0)
        {
            Debug.LogWarning("Screen config is empty or null.");
            return;
        }

        // Loop through all navigation elements and set up their navigation
        foreach(var element in screenConfig.navigationElements)
        {
            SetupNavigation(element);
        }

        // Set the first element as selected and highlighted
         screenConfig.SetInitialSelection(); 
    }

    // Setup the navigation for each element in the screen
    private static void SetupNavigation(ScreenFlowConfig.NavigationElement element)
    {
        var navigation = new Navigation { mode = Navigation.Mode.Explicit };
        if(element.left != null)
        {
            navigation.selectOnLeft = element.left.GetComponent<Selectable>();
        }
        else
        {
            navigation.selectOnLeft = null;
        }

        if(element.right != null)
        {
            navigation.selectOnRight = element.right.GetComponent<Selectable>();
        }
        else
        {
            navigation.selectOnRight = null;
        }

        if(element.up != null)
        {
            navigation.selectOnUp = element.up.GetComponent<Selectable>();
        }
        else
        {
            navigation.selectOnUp = null;
        }

        if(element.down != null)
        {
            navigation.selectOnDown = element.down.GetComponent<Selectable>();
        }
        else
        {
            navigation.selectOnDown = null;
        }


        var selectable = element.buttonObject.GetComponent<Selectable>();
        if(selectable != null)
        {
            selectable.navigation = navigation;
        }
    }

    public static void SetupRememberPreviousNavigation(GameObject selectedElement, GameObject previousElement)
    {
        if(selectedElement == null || previousElement == null)
        {
            Debug.LogWarning("Selected element or previous element is null.");
            return;
        }

        // Ensure selected element has a Button component
        var button = selectedElement.GetComponent<Button>();
        if(button == null)
        {
            Debug.LogWarning("Selected element does not have a Button component.");
            return;
        }

        // Ensure previous element has a Selectable component
        var previousSelectable = previousElement.GetComponent<Selectable>();
        if(previousSelectable == null)
        {
            Debug.LogWarning("Previous element does not have a Selectable component.");
            return;
        }

        // Retrieve current navigation settings
        Navigation navigation = button.navigation;

        // Set previous element as the navigation target in all directions where not null
        if(navigation.selectOnLeft != null)
        {
            navigation.selectOnLeft = previousSelectable;
        }
        if(navigation.selectOnRight != null)
        {
            navigation.selectOnRight = previousSelectable;
        }
        if(navigation.selectOnUp != null)
        {
            navigation.selectOnUp = previousSelectable;
        }
        if(navigation.selectOnDown != null)
        {
            navigation.selectOnDown = previousSelectable;
        }

        // Reassign the modified navigation struct back to the button component
        button.navigation = navigation;
    }

}
