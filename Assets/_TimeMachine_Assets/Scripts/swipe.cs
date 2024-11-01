using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class swipe : MonoBehaviour
{
    public GameObject eventSystemObject;
    public GameObject shakeParentObject;
    public Color[] colors;
    public GameObject scrollbar, imageContent;
    private float scroll_pos = 0;
    float[] pos;
    private bool runIt = false;
    private float time;
    private Button takeTheBtn;
    int btnNumber;
    [SerializeField] public AudioSource audioSource;
    [SerializeField] private AudioClip swapSound;
    [SerializeField] public AudioClip stampOpenSound;
    [SerializeField] public AudioClip stampSound;


    private int currentCard;
    // Start is called before the first frame update
    void Start()
    {
        pos = new float[transform.childCount];
        float distance = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }
      
    }
    public void AccomplishWorld()
    {
        var currentWorld = PlayerPrefsConfiguration.GetCurrentWorldID() - 1;
        currentWorld--;
        if (currentWorld >= 0 && currentWorld < pos.Length)
        {
            ScrollToItem(currentWorld);
            var levelWindow = transform.GetChild(currentWorld).GetComponent<LevelWindow>();
            currentWorld++;
            LevelWindow nextWorldWIndow = null;
            if (currentWorld >= 0 && currentWorld < pos.Length)
            {
                nextWorldWIndow = transform.GetChild(currentWorld).GetComponent<LevelWindow>();
            }

                levelWindow.WorldAccomplished(this, nextWorldWIndow); 
        }
    }
    
    public void HighlightAndReferesh()
    {
        var currentWorld = LevelManager.worldIdToPlay;
        if (currentWorld >= 0 && currentWorld < pos.Length)
        {
            var obj = transform.GetChild(currentWorld).GetChild(0);
            iTween.ScaleTo(obj.gameObject, iTween.Hash(
      "scale", Vector3.one * 1.07f, // Slightly larger scale for highlight
      "time", 0.5f,
      "easeType", iTween.EaseType.easeInOutSine,
      "loopType", iTween.LoopType.pingPong
  ));

            ScrollToItem(currentWorld);
        }
     
    }
    private void OnEnable()
    {
        pos = new float[transform.childCount];
        float distance = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        } 
    }
    // Update is called once per frame
    void Update()
    {
        pos = new float[transform.childCount];
        float distance = 1f / (pos.Length - 1f);

        if (runIt)
        {
            GecisiDuzenle(distance, pos, takeTheBtn);
            time += Time.deltaTime;

            if (time > 1f)
            {
                time = 0;
                runIt = false;
            }
        }

        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }

        if (Input.GetMouseButton(0))
        {
            scroll_pos = scrollbar.GetComponent<Scrollbar>().value;
        }
        else
        {
            for (int i = 0; i < pos.Length; i++)
            {
                if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
                {
                    scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[i], 0.1f);
                }
            }
        }


        for (int i = 0; i < pos.Length; i++)
        {
            if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
            {
                transform.GetChild(i).localScale = Vector2.Lerp(transform.GetChild(i).localScale, new Vector2(1f, 1f), 0.1f);
                imageContent.transform.GetChild(i).localScale = Vector2.Lerp(imageContent.transform.GetChild(i).localScale, new Vector2(1.7f, 1.7f), 0.1f);
                 
                if(i!=currentCard)
                {
                    currentCard = i;
                    audioSource.PlayOneShot(swapSound);
                }

                //                imageContent.transform.GetChild(i).GetComponent<Image>().color = colors[1];
                for (int j = 0; j < pos.Length; j++)
                {
                    if (j != i)
                    {
                        //   imageContent.transform.GetChild(j).GetComponent<Image>().color = colors[0];
                        if (j == (i - 1) || j == (i + 1))
                        {
                            imageContent.transform.GetChild(j).localScale = Vector2.Lerp(imageContent.transform.GetChild(j).localScale, new Vector2(0.8f, 0.8f), 0.1f);
                            transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.8f, 0.8f), 0.1f);
                        }
                        if (j == (i - 2) || j == (i + 2))
                        {
                            imageContent.transform.GetChild(j).localScale = Vector2.Lerp(imageContent.transform.GetChild(j).localScale, new Vector2(0.65f, 0.65f), 0.1f);
                            transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.65f, 0.65f), 0.1f);
                        }
                        if (j == (i - 3) || j == (i + 3))
                        {
                            imageContent.transform.GetChild(j).localScale = Vector2.Lerp(imageContent.transform.GetChild(j).localScale, new Vector2(0.3f, 0.3f), 0.1f);
                            transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.3f, 0.3f), 0.1f);
                        }
                        if (j == (i - 4) || j == (i + 4))
                        {
                            imageContent.transform.GetChild(j).localScale = Vector2.Lerp(imageContent.transform.GetChild(j).localScale, new Vector2(0.2f, 0.2f), 0.1f);
                            transform.GetChild(j).localScale = Vector2.Lerp(transform.GetChild(j).localScale, new Vector2(0.2f, 0.2f), 0.2f);
                        }
                    }
                }
            }
        }
    }

    // UI_Fields.LevelWindowsParentObject.GetComponent<swipe>().ScrollToItem(PlayerPrefsConfiguration.GetCurrentWorldID());
    IEnumerator AutoScroll()
    {
        int index = 0;
        while (true) // Infinite loop
        {
            ScrollToItem(PlayerPrefsConfiguration.GetCurrentWorldID() - 1);
            if(pos.Length!=0)
            index = (index + 1) % pos.Length; // Cycle through the indices
            yield return new WaitForSeconds(10); // Wait for 5 seconds
        }
    }

    private void GecisiDuzenle(float distance, float[] pos, Button btn)
    {
        // btnSayi = System.Int32.Parse(btn.transform.name);

        for (int i = 0; i < pos.Length; i++)
        {
            if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
            {
                scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[btnNumber], 1f * Time.deltaTime);

            }
        }

        for (int i = 0; i < btn.transform.parent.transform.childCount; i++)
        {
            btn.transform.name = ".";
        }

    }
    public void WhichBtnClicked(Button btn)
    {
        btn.transform.name = "clicked";
        for (int i = 0; i < btn.transform.parent.transform.childCount; i++)
        {
            if (btn.transform.parent.transform.GetChild(i).transform.name == "clicked")
            {
                btnNumber = i;
                takeTheBtn = btn;
                time = 0;
                scroll_pos = (pos[btnNumber]);
                runIt = true;
            }
        }

    

    }
    
    public void Referesh()
    {
        audioSource.PlayOneShot(swapSound);
        ScrollToItem(LevelManager.worldIdToPlay);
    }

    private void ScrollToItem(int itemIndex)
    {
        if (itemIndex >= 0 && itemIndex < pos.Length)
        {
            float targetPos = pos[itemIndex];
            scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, targetPos, 0.00000000001f);
            scroll_pos = targetPos; // Update scroll_pos to ensure smooth transition in Update
        }
    }
}