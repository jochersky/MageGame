using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TrueEndingScene : MonoBehaviour
{
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private Color endingFadeColor;
    [SerializeField] private GameObject continueButton;
    [SerializeField] private PostRunStatsMenuUI postRunStats;
    
    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(continueButton);
        SaveSystem.Save();
    }

    public void OnContinueClicked()
    {
        StartCoroutine(ShowStatsScreenAfterDelay());
    }
    
    private IEnumerator ShowStatsScreenAfterDelay()
    {
        continueButton.SetActive(false);
        yield return new WaitForSeconds(0.2f);
        
        // postRunStats.ShowMenu("BRINGING ABOUT A NEW AGE");
        GameManager.Instance.WinSequence("BRINGING ABOUT A NEW AGE");
        
        SaveSystem.Save();
    }
}
