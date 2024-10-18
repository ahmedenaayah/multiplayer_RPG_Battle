//using UnityEditor;
//using UnityEditor.Callbacks;
#if UNITY_IOS
//using UnityEditor.iOS.Xcode;
//using System.IO;

public class PostBuildStep
{/*
    // Description for IDFA usage request
    private const string k_TrackingDescription = "Your data will be used to provide you a better and personalized ad experience.";

    /// <summary>
    /// Callback method executed after the build process to modify the Xcode project.
    /// <para>Developer: Mohd Sufeyan</para>
    /// <para>Created on: July 26, 2024</para>
    /// </summary>
    /// <param name="buildTarget">The target platform of the build.</param>
    /// <param name="pathToXcode">The path to the Xcode project directory.</param>
    [PostProcessBuild(0)]
    public static void OnPostProcessBuild(BuildTarget buildTarget, string pathToXcode)
    {
        if (buildTarget == BuildTarget.iOS)
        {
            AddPListValues(pathToXcode);
        }
    }

    /// <summary>
    /// Adds or updates the IDFA usage description in the Info.plist file.
    /// </summary>
    /// <param name="pathToXcode">The path to the Xcode project directory.</param>
    static void AddPListValues(string pathToXcode)
    {
        // Retrieve the plist file from the Xcode project directory:
        string plistPath = Path.Combine(pathToXcode, "Info.plist");
        PlistDocument plistObj = new PlistDocument();

        // Read the existing values from the plist file:
        plistObj.ReadFromString(File.ReadAllText(plistPath));

        // Access the root dictionary of the plist:
        PlistElementDict plistRoot = plistObj.root;

        // Set the IDFA usage description key-value in the plist:
        plistRoot.SetString("NSUserTrackingUsageDescription", k_TrackingDescription);

        // Save the changes back to the plist file:
        File.WriteAllText(plistPath, plistObj.WriteToString());
    }*/
}
#endif
