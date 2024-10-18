using System.Net;
using UnityEngine.Device;

public static class CheckInternet
{
    private static bool isCheckingNetInProgress;
    private static bool isConnected;

    /// <summary>
    /// Checks if the device has internet connectivity by evaluating the application's internet reachability.
    /// <para>Developer: Mohd Sufeyan</para>
    /// <para>Created on: July 26, 2024</para>
    /// </summary>
    /// <returns>Returns true if the internet is reachable; otherwise, false.</returns>
    public static bool isInternetConnected()
    {
        if (Application.internetReachability == UnityEngine.NetworkReachability.NotReachable)
        {
            AlertManager.Instance.InvokeAlertBox(AlertManager.Alert.NoInternet);
            return false;
        }
        return true;
    }

    /// <summary>
    /// Checks the internet connection by attempting to access a known URL (e.g., Google).
    /// <para>This method ensures that a network check is not performed concurrently by maintaining a flag.</para>
    /// </summary>
    /// <returns>Returns true if the connection to the URL is successful; otherwise, false.</returns>
    private static bool CheckInterentConnection()
    {
        if (isCheckingNetInProgress)
        {
            return false;
        }
        isCheckingNetInProgress = true;
        try
        {
            using (var client = new WebClient())
            using (var stream = new WebClient().OpenRead("http://www.google.com"))
            {
                isCheckingNetInProgress = false;
                isConnected = true;
                return isConnected;
            }
        }
        catch
        {
            isConnected = false;
            isCheckingNetInProgress = false;
            return isConnected;
        }
    }
}
