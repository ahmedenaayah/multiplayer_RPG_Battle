using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public static class ScreenFlowManager
{
    // Static method to set up the screen
    public static void SetScreen(ScreenFlowConfig screenConfig)
    {
        if(screenConfig == null || screenConfig.navigationElements.Count == 0)
        {
            Debug.LogWarning("Screen config is empty or null.");
            return;
        }

        // Loop through all navigation elements and set up their navigation
        foreach(var element in screenConfig.navigationElements)
        {
            SetupNavigation(element, screenConfig);
        }

        // Set the first element as selected and highlighted
         screenConfig.SetInitialSelection(); 
    }

    // Setup the navigation for each element in the screen
    private static void SetupNavigation(ScreenFlowConfig.NavigationElement element, ScreenFlowConfig config)
    {
        var navigation = new Navigation { mode = Navigation.Mode.Explicit };
        navigation.selectOnLeft = element.left?.GetComponent<Selectable>();
        navigation.selectOnRight = element.right?.GetComponent<Selectable>();
        navigation.selectOnUp = element.up?.GetComponent<Selectable>();
        navigation.selectOnDown = element.down?.GetComponent<Selectable>();

        var selectable = element.buttonObject.GetComponent<Selectable>();
        if(selectable != null)
        {
            selectable.navigation = navigation;
        }
    } 
}
