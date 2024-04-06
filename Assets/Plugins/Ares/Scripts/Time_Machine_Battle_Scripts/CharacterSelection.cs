using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 
/// </summary>
public class CharacterSelection : MonoBehaviour
{
    /// <summary>
    /// 
    /// </summary>
    public void SelectCharacter(int id)
    {
        PlayerPrefsConfiguration.currentPlayerId = id;
        SceneManager.LoadScene(2);
    }
}
