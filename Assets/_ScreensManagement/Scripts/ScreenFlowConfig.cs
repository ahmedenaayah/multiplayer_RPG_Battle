using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ScreenFlowConfig : MonoBehaviour
{
    [System.Serializable]
    public class NavigationElement
    {
        public GameObject buttonObject; // The button UI element
        [Space]
        public GameObject left;         // Left navigation target
        public GameObject right;        // Right navigation target
        public GameObject up;           // Up navigation target
        public GameObject down;         // Down navigation target
        [Space]
        public GameObject highlighter;  // Highlighter object for the button       
        public bool rememberPreviousSelection = false;

        public void Highlight()
        {
            if(highlighter != null)
            {
                highlighter.SetActive(true);
            }
            else
            {
                var image = buttonObject.GetComponent<RawImage>();
                if(image != null) image.color = Color.black; // Highlight color (can be customized)
            }
        }

        public void Unhighlight()
        {
            if(highlighter != null)
            {
                highlighter.SetActive(false);
            }
            else
            {
                var image = buttonObject.GetComponent<RawImage>();
                if(image != null) image.color = Color.white; // Reset to default color
            }
        }
    }


    public List<NavigationElement> navigationElements = new List<NavigationElement>();
    private NavigationElement currentSelectedNavigationElement;

    public bool isScrollable = false; // Whether the screen is scrollable or not
    public ScrollRect scrollRect;    // ScrollRect component if needed

    private bool isStandAlonePlatform; 
    private void Start()
    {
        isStandAlonePlatform = true;
#if UNITY_IOS || UNITY_ANDROID || UNITY_EDITOR
        isStandAlonePlatform = false;
#endif

        foreach(var obj in navigationElements)
        {
            obj.Unhighlight();
        }
    }

    private void Update()
    {
        if(!isStandAlonePlatform)
        {
            return;
        }
        if(EventSystem.current == null)
        {
            return;
        }
        GameObject selectedGameObject = EventSystem.current.currentSelectedGameObject;

        if(selectedGameObject != null)
        {
            // Find the NavigationElement associated with the selected GameObject
            NavigationElement selectedElement = FindNavigationElementByButton(selectedGameObject);

            // If the selection has changed, highlight the new selection and unhighlight the previous one
            if(selectedElement != currentSelectedNavigationElement)
            {
                if(currentSelectedNavigationElement != null)
                {
                    UnhighlightPreviousSelection();
                    if(selectedElement != null&& selectedElement.rememberPreviousSelection)
                    {

                        ScreenFlowManager.SetupRememberPreviousNavigation(selectedElement.buttonObject, currentSelectedNavigationElement.buttonObject);
                    }
                }

                if(selectedElement != null)
                {
                    HighlightNewSelection(selectedElement);

                    // Handle scrolling if enabled
                    if(isScrollable)
                    {
                        ScrollToElement(selectedGameObject);
                    }
                }

                // Update the current selected element
                currentSelectedNavigationElement = selectedElement;
            }
        }
    }

    private NavigationElement FindNavigationElementByButton(GameObject selectedGameObject)
    {
        // Find and return the NavigationElement that contains the selected button object
        foreach(var navElement in navigationElements)
        {
            if(navElement.buttonObject == selectedGameObject)
            {
                return navElement;
            }
        }

        return null; // If not found, return null
    }

    private void HighlightNewSelection(NavigationElement selectedElement)
    {
        selectedElement.Highlight(); // Highlight the selected button
    }

    private void UnhighlightPreviousSelection()
    {
        if(currentSelectedNavigationElement != null)
        {
            currentSelectedNavigationElement.Unhighlight(); // Unhighlight the previous button
        }
    }

    // Scroll to the selected element if the screen is scrollable
    private void ScrollToElement(GameObject selectedElement)
    {
        if(scrollRect != null)
        {
            RectTransform itemRect = selectedElement.GetComponent<RectTransform>();
            if(itemRect != null)
            {
                // Scroll to the element (assuming vertical scrolling for now)
                Vector2 targetPosition = new Vector2(0, itemRect.localPosition.y);
                scrollRect.content.anchoredPosition = targetPosition;
            }
        }
    }

    // Call this method to set the first selected element initially
    public void SetInitialSelection()
    {
        if(navigationElements.Count > 0)
        {
            foreach(var element in navigationElements)
            {
                element.Unhighlight();
            }

            // Set the first navigation element as selected if no current selection exists
            EventSystem.current.SetSelectedGameObject(navigationElements[0].buttonObject);
            EventSystem.current.firstSelectedGameObject = navigationElements[0].buttonObject;
        }
    }
}
