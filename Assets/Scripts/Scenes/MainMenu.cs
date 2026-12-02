using System;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private EventSystem eventSystem;
    [Header("Buttons")]
    [SerializeField] private Button playButton;             // Main Menu
    [SerializeField] private Button continueButton;         //      Play Menu
    [SerializeField] private Button newGameButton;          //      Play Menu
    [SerializeField] private Button overwriteButton;        //          Overwrite Menu
    [SerializeField] private Button overwriteBackButton;    //          Overwrite Menu
    [SerializeField] private Button tutorialButton;         //      Play Menu
    [SerializeField] private Button playBackButton;         //      Play Menu
    [SerializeField] private Button settingsButton;         // Main Menu
    [SerializeField] private Button settingsBackButton;     //      Settings Menu
    [SerializeField] private Button statsButton;            // Main Menu
    [SerializeField] private Button clearStatsButton;       //      Stats Menu
    [SerializeField] private Button statsBackButton;        //      Stats Menu
    [SerializeField] private Button clearStatsConfirmButton;//          Clear Stats Menu
    [SerializeField] private Button clearStatsBackButton;   //          Clear Stats Menu
    [SerializeField] private Button quitButton;             // Main Menu
    [Header("Sub Menus")]
    [SerializeField] private GameObject mainMenu;           // Play   Settings    Stats   Quit
    [SerializeField] private GameObject playSubMenu;        // New Game  Load Game  Tutorial
    [SerializeField] private GameObject overwritePopUp;     // Play Menu -> Overwrite Menu
    [SerializeField] private GameObject settingsSubMenu;
    [SerializeField] private GameObject statsSubMenu;
    [SerializeField] private GameObject clearStatsSubMenu;  // Stats Menu -> Clear Stats Menu
    [Header("Selected Elements")]
    [SerializeField] private GameObject mainSelected;
    [SerializeField] private GameObject playSubMenuSelected;
    [SerializeField] private GameObject settingsSubMenuSelected;
    [SerializeField] private GameObject statsSubMenuSelected;
    [Header("Scenes")]
    [SerializeField] private string newGameScene;
    [SerializeField] private string tutorialScene;
    [Header("Debug")]
    [SerializeField] private bool skipTutorial;

    private SceneDictionary _sceneDictionary;

    private void Start() 
    {
        _sceneDictionary = new();

        // When playing for the first time, skip the main menu
        // and go directly into the tutorial.
        Debug.Log($"save data exists: {SaveSystem.SaveDataExists()}");
        
        bool goToTutorial = !skipTutorial && !SaveSystem.SaveDataExists();

        /*
         *  Assign listeners for opening and closing menus
         */
        
        // First start 
        if (goToTutorial)
        {
            playButton.onClick.AddListener(() => OnSceneButtonPressed(tutorialScene));
        }
        // Standard start
        else
        {
            playButton.onClick.AddListener(() => ShowNewMenu(mainMenu, playSubMenu, playSubMenuSelected));
            
            bool continueAvailable = GameManager.Instance.LastStage != StageScenes.DUNGEON1;
            continueButton.interactable = continueAvailable;
            if (continueAvailable)
            {
                string stageSceneName = _sceneDictionary.GetSceneName(GameManager.Instance.LastStage);
                continueButton.onClick.AddListener(() => OnSceneButtonPressed(stageSceneName));
            }
            newGameButton.onClick.AddListener(OnNewGamePressed);
            // continueButton.onClick.AddListener(() => OnSceneButtonPressed(loadGameScene));
            tutorialButton.onClick.AddListener(() => OnSceneButtonPressed(tutorialScene));
            playBackButton.onClick.AddListener(() => ShowNewMenu(playSubMenu, mainMenu, mainSelected));
            
            overwriteButton.onClick.AddListener(SaveSystem.ResetToStartingSaveState);
            overwriteButton.onClick.AddListener(() => OnSceneButtonPressed(newGameScene));
            overwriteBackButton.onClick.AddListener(() => ShowNewMenu(overwritePopUp, playSubMenu, playSubMenuSelected));
        }
        
        settingsButton.onClick.AddListener(() => ShowNewMenu(mainMenu, settingsSubMenu, settingsSubMenuSelected));
        settingsBackButton.onClick.AddListener(() => ShowNewMenu(settingsSubMenu, mainMenu, mainSelected));
        
        statsButton.onClick.AddListener(() => ShowNewMenu(mainMenu, statsSubMenu, statsSubMenuSelected));
        statsBackButton.onClick.AddListener(() => ShowNewMenu(statsSubMenu, mainMenu, mainSelected));
        clearStatsButton.onClick.AddListener(() => ShowNewMenu(statsSubMenu, clearStatsSubMenu, clearStatsBackButton.gameObject));
        clearStatsConfirmButton.onClick.AddListener(OnClearStatsPressed);
        clearStatsBackButton.onClick.AddListener(() => ShowNewMenu(clearStatsSubMenu, statsSubMenu, clearStatsButton.gameObject));
        
        quitButton.onClick.AddListener(Application.Quit);
    }

    private void OnNewGamePressed() {
        // No saved game detected
        if (GameManager.Instance.LastStage == StageScenes.DUNGEON1) {
            SaveSystem.ResetToStartingSaveState();
            OnSceneButtonPressed(newGameScene);
        }
        else {
            ShowNewMenu(playSubMenu, overwritePopUp, overwriteBackButton.gameObject);
            // TODO
        }
    }

    private void OnClearStatsPressed()
    {
        // TODO: actually clear stats
        SaveSystem.ClearGameSaveData();
        SaveSystem.Load();
        
        ShowNewMenu(clearStatsSubMenu, statsSubMenu, statsBackButton.gameObject);
    }

    private void ToggleContinueButton()
    {
        
        if (GameManager.Instance.LastStage == StageScenes.DUNGEON1)
        {
            continueButton.interactable = false;
        }
    }

    private void ShowNewMenu(GameObject currentMenu, GameObject newMenu, GameObject objectToSelect)
    {
        currentMenu.SetActive(false);
        newMenu.SetActive(true);
        eventSystem.SetSelectedGameObject(objectToSelect);
    }

    private void OnSceneButtonPressed(string sceneName, float fadeInSpeed = 1f, float fadeOutSpeed = 1f, Color fadeOutColor = default)
    {
        SceneManagement.SwapScene(sceneName, fadeInSpeed, fadeOutSpeed, fadeOutColor);
    }
}
