using UnityEngine;
using UnityEngine.UI;

public class TrueEndingScene : MonoBehaviour
{
    [SerializeField] private Color endingFadeColor;
    
    private void Start()
    {
        SaveSystem.Save();
    }

    public void OnContinueClicked()
    {
        SceneManagement.SwapScene("MainMenu", 5, 2, endingFadeColor);
    }
}
