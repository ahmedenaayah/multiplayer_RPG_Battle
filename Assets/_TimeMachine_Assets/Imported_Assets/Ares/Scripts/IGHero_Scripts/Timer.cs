using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Ares.Examples;

/// <summary>Class representing a timer.</summary>
public class Timer : MonoBehaviour
{
    public static Timer Instance { get; private set; }
    public bool isRunning = false;
    public float gameTimer = 0f;
    public float gameTimerSpeed = 300f;

    private string timerPlayerPref = "user_time";

    /// <summary>Initializes the singleton instance of this class.</summary>
    /// <remarks>
    /// If an instance of this class already exists, the new instance will be destroyed.
    /// Otherwise, the new instance will be set as the singleton instance and will persist across scene changes.
    /// </remarks>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
    }
    /// <summary>Updates the game timer if the game is running.</summary>
    /// <remarks>The game timer is updated by adding the product of the time elapsed since the last frame and the game timer speed to the current game timer value.</remarks>
    private void Update()
    {
        if (isRunning)
        {
            gameTimer += Time.deltaTime * gameTimerSpeed;
        }
    }
    /// <summary>Gets the current time of a player in the format of "hh:mm".</summary>
    /// <param name="playerId">The ID of the player.</param>
    /// <returns>The current time of the player in the format of "hh:mm".</returns>
    /// <remarks>
    /// The current time of the player is retrieved from the PlayerPrefs using the timerPlayerPref and playerId.
    /// The time is then converted to hours and minutes and formatted as "hh:mm".
    /// </remarks>
    public string GetPlayerTime(int playerId)
    {
        var currTimeString = PlayerPrefs.GetString(timerPlayerPref + playerId, 0.ToString());
        long currGameTimer = long.Parse(currTimeString);

        //  var seconds = (int)(currGameTimer % 60);
        var minutes = (int)(currGameTimer / 60) % 60;
        var hours = (int)(currGameTimer / 3600) % 24;

        var timerString = string.Format("{0:00}:{1:00}", hours, minutes);

        // Debug.Log(timerString);
        return timerString;
    }
    /// <summary>Starts the timer for a given player.</summary>
    /// <param name="playerId">The ID of the player whose timer is being started.</param>
    /// <remarks>If the timer is already running, this method does nothing.</remarks>
    public void TimerStart(int playerId)
    {
        if (!isRunning)
        {
            // print("START");
            gameTimer = long.Parse(PlayerPrefs.GetString(timerPlayerPref + playerId, 0.ToString()));
            isRunning = true;

        }
    }

    /// <summary>Stops the timer and saves the current game time for a specific player.</summary>
    /// <param name="playerId">The ID of the player whose game time is being saved.</param>
    public void TimerStop(int playerId)
    {
        if (isRunning)
        {
            //print("STOP");
            isRunning = false;
            var currGameTime = ((int)gameTimer);
            PlayerPrefs.SetString(timerPlayerPref + playerId, currGameTime.ToString());
        }
    }
    /// <summary>Resets the timer for a specific player.</summary>
    /// <param name="playerId">The ID of the player whose timer is being reset.</param>
    /// <remarks>
    /// This method sets the timer for the specified player to 0 and stops the timer.
    /// </remarks>
    public void TimerReset(int playerId)
    {
        // print("RESET"); 
        isRunning = false;
        PlayerPrefs.SetString(timerPlayerPref + playerId, 0.ToString());
    }
    /// <summary>Stops the timer for the current player when the application is quitting.</summary>
    private void OnApplicationQuit()
    {
        TimerStop(PlayerPrefsConfiguration.currentPlayerId);
    }
    /// <summary>Sets the timer for a specific player.</summary>
    /// <param name="playerId">The ID of the player.</param>
    /// <param name="time">The time to set for the player's timer.</param>
    public void SetTimer(int playerId, string time)
    {
        PlayerPrefs.SetString(timerPlayerPref + playerId, time);

    }
    /// <summary>Gets the timer value for a specific player.</summary>
    /// <param name="playerId">The ID of the player.</param>
    /// <returns>The timer value for the specified player.</returns>
    public string GetTimer(int playerId)
    {
        return PlayerPrefs.GetString(timerPlayerPref + playerId, 0.ToString());
    }
    /* 
      public void TimerStart()
      {
          if (!isRunning)
          {
              print("START");
              isRunning = true;
              startTime = Time.time;
          }
      }

      public void TimerStop()
      {
          if (isRunning)
          {
              print("STOP");
              isRunning = false;
              stopTime = timerTime;
          }
      }

      public void TimerReset()
      {
          print("RESET");
          stopTime = 0;
          isRunning = false;
       }

      // Update is called once per frame
      void Update()
      {
          timerTime = stopTime + (Time.time - startTime);
          int minutesInt = (int)timerTime / 60;
          int secondsInt = (int)timerTime % 60;
          int seconds100Int = (int)(Mathf.Floor((timerTime - (secondsInt + minutesInt * 60)) * 100));

          if (isRunning)
          {
             var timerMinutes = (minutesInt < 10) ? "0" + minutesInt : minutesInt.ToString();
             var timerSeconds = (secondsInt < 10) ? "0" + secondsInt : secondsInt.ToString();
             var timerSeconds100 = (seconds100Int < 10) ? "0" + seconds100Int : seconds100Int.ToString();

              playerTime = timerMinutes + ":" + timerSeconds + ":" + timerSeconds100;

              Debug.LogError(playerTime);
          }
      }*/
}
