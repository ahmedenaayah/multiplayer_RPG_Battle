
using System.Collections.Generic;
using Ares.Examples;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AspectRatioController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI xScale;
    [SerializeField] private TextMeshProUGUI yScale;
    [SerializeField] private TextMeshProUGUI resizeScale;


    [SerializeField] private Slider xScaleSlider;
    [SerializeField] private Slider yScaleSlider;
    [SerializeField] private Slider resizer;


    [SerializeField] private List<Ares.Examples.ActorComponentHolder> actorComponentHolders;

    public List<Hero> heroes;
    public List<Villain> villians;


    private CameraAspectRatioScaler cameraAspectRatioScaler;

    private void Start()
    {
        cameraAspectRatioScaler = GetComponent<CameraAspectRatioScaler>();


    }

    private void Update()
    {
        var xFactor = xScaleSlider.value;
        var yFactor = yScaleSlider.value;
        var scaler = resizer.value;

        cameraAspectRatioScaler.UpdateScale(xFactor, yFactor);
        xScale.text = xFactor.ToString();
        yScale.text = yFactor.ToString();
        resizeScale.text = scaler.ToString();
        // if(Input.GetKeyDown(KeyCode.Space))
        {
            foreach (var actor in actorComponentHolders)
            {
                //if (actor.myActor)
                //  Debug.LogError(".. "+ actor.myActor.DisplayName);
                actor.transform.localScale = new Vector2(resizer.value, resizer.value);

            }
        }
        //foreach(var actor in heroes)
        //{
        //    // if (actor.myActor)
        //    {
        //        if (actor.transform)
        //        {
        //            actor.gameObject.transform.localScale = new Vector2(resizer.value, resizer.value);

        //        }

        //    }
        //}
        //foreach (var actor in villians)
        //{
        //    // if (actor.myActor)
        //    {
        //        if (actor.transform)
        //        {
        //            Debug.LogError("Villain size changing");
        //            actor.gameObject.transform.localScale = new Vector2(resizer.value, resizer.value);

        //        }

        //    }
        //}




    }
}
