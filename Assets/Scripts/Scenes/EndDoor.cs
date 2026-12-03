using System.Collections;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EndDoor : MonoBehaviour
{
    [SerializeField] private int embersRequiredCount = 5000;
    [SerializeField] private TextMeshProUGUI emberCount;
    [SerializeField] private TextMeshProUGUI embersDepositedCount;
    [SerializeField] private EndDoorNPC endDoorNPC;
    [SerializeField] private GameObject offeringButton;
    [SerializeField] private GameObject endRunButton;
    [SerializeField] private GameObject enterButton;
    [SerializeField] private Image doorImage;
    [SerializeField] private Sprite openedDoor;
    [SerializeField] private string endingSceneName;
    [SerializeField] private Color endingFadeColor;
    [SerializeField] private ParticleSystem particles;
    [SerializeField] private PostRunStatsMenuUI postRunStats;
    private EventSystem _eventSystem;
    
    private int _embersAmt;
    private int _embersDeposited;
    private bool _extraOfferingComplete;
    
    private void Start()
    {
        _eventSystem = EventSystem.current;
        
        offeringButton.SetActive(false);
        enterButton.SetActive(false);

        endDoorNPC.OnStoppedTalking += ShowOfferingButton;
        
        _embersAmt = GameManager.Instance.EmberStats[0];
        _embersDeposited = GameManager.Instance.EmberStats[1];

        emberCount.text = $"*~ {_embersAmt}";
        embersDepositedCount.text = $"*~ {_embersDeposited % embersRequiredCount} / {embersRequiredCount}";
        
        endDoorNPC.InitiateDialogue();
    }

    private void ShowOfferingButton()
    {
        offeringButton.SetActive(true);
        Button button = offeringButton.GetComponent<Button>();
        StartCoroutine(EnableButtonAfterDelay(button));
    }

    public void ShowEndRunButton()
    {
        endRunButton.SetActive(true);
        Button button = endRunButton.GetComponent<Button>();
        StartCoroutine(EnableButtonAfterDelay(button));
    }
    
    public void UpdateEmberTotal()
    {
        particles.Play();
        
        _embersDeposited += _embersAmt;
        emberCount.text = $"*~ 0";
        // int displayedAmt = _embersDeposited % // TODO: fix math for displaying new embers deposited amount
        embersDepositedCount.text = $"*~ {_embersDeposited % embersRequiredCount} / {embersRequiredCount}";

        // Unlock true ending
        if (_embersDeposited >= embersRequiredCount)
            StartCoroutine(OpenDoorAfterDelay());
        else
            ShowEndRunButton();
        
        offeringButton.SetActive(false);
        
        SaveSystem.Load();
    }

    public void GoToRealEnding()
    {
        SceneManagement.SwapScene(endingSceneName, 1f, 0.5f, endingFadeColor);
    }

    public void ShowPostRunStatsScreen()
    {
        StartCoroutine(ShowStatsScreenAfterDelay());
    }

    public void Save(ref GameSaveData data)
    {
        data.totalEmbersDeposited = _embersDeposited;
    }
    
    private IEnumerator EnableButtonAfterDelay(Button button)
    {
        yield return new WaitForSeconds(0.2f);
        button.interactable = true;
        _eventSystem.SetSelectedGameObject(button.gameObject);
    }

    private IEnumerator ShowStatsScreenAfterDelay()
    {
        endRunButton.SetActive(false);
        yield return new WaitForSeconds(0.2f);
        
        // postRunStats.ShowMenu();
        GameManager.Instance.WinSequence("ETERNAL FLAME REINVIGORATED");
        
        SaveSystem.Save();
    }
    
    private IEnumerator OpenDoorAfterDelay()
    {
        endRunButton.SetActive(false);
        yield return new WaitForSeconds(1f);
        doorImage.sprite = openedDoor;
        yield return new WaitForSeconds(0.5f);
        _eventSystem.SetSelectedGameObject(enterButton);
        enterButton.SetActive(true);
    }
}
