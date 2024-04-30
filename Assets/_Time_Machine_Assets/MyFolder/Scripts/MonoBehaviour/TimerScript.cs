using UnityEngine;
using UnityEngine.UI;

public class TimerScript : MonoBehaviour
{
    public Text hourFirstDigit;
    public Text hourSecondDigit;
    [Space]
    public Text minuteFirstDigit;
    public Text minuteSecondDigit;
    [Space]
    public Text secondFirstDigit;
    public Text secondSecondDigit;

    private float startTime;

    void Start()
    {
        startTime = Time.time;
    }

    void Update()
    {
        float t = Time.time - startTime;

        string hours = ((int)t / 3600).ToString("00");
        string minutes = ((int)t / 60 % 60).ToString("00");
        string seconds = (t % 60).ToString("00");

        hourFirstDigit.text = hours[0].ToString();
        hourSecondDigit.text = hours[1].ToString();
        minuteFirstDigit.text = minutes[0].ToString();
        minuteSecondDigit.text = minutes[1].ToString();
        secondFirstDigit.text = seconds[0].ToString();
        secondSecondDigit.text = seconds[1].ToString();
    }
}
