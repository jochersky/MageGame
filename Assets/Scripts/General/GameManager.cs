using System;
using System.Data;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

public class GameManager : MonoBehaviour
{
    [Header("Level References")]
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private EndDoor endDoor;
    [Header("Player References")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject baseCharacterPrefab;
    [SerializeField] private GameObject pyromancerPrefab;
    [SerializeField] private GameObject houndPrefab;
    [SerializeField] private GameObject wardenPrefab;
    [SerializeField] private CharacterInfo baseCharacterInfo;
    [SerializeField] private CharacterInfo pyromancerInfo;
    [SerializeField] private CharacterInfo houndInfo;
    [SerializeField] private CharacterInfo wardenInfo;
    [Header("UI References")]
    [SerializeField] private HUDBar healthBar;
    [SerializeField] private HUDBar manaBar;
    [SerializeField] private FullScreenEffect fullScreenEffect;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private EquippedUI equippedUI;
    [SerializeField] private PostRunStatsMenuUI postRunStatsMenuUI;
    [SerializeField] private GameObject listItemPrefab;
    [SerializeField] private StatsMenu statsMenu;
    [Header("Settings")] 
    [SerializeField] private StageScenes nextStage;
    [SerializeField] private bool recordTimeInScene = true;
    [SerializeField] private bool recordSuccessfulRun;
    [SerializeField] private AudioClip sceneMusic;
    [Header("Debugging")]
    [SerializeField] private bool debug;
    [SerializeField] private GameObject debugPlayerObject;

    private MapGenerator _mapGenerator;
    
    private bool _playerComponentLoaded = false;
    private bool _inventoryManagerLoaded = false;
    private bool _playerDied = false;
    private bool _savedToProfile = false;
    private bool _saveTimeForStage = false;
    private bool _resetTime = false;
    
    private CountdownTimer _loadTimer;
    
    // Stats 
    private string _currentStage;
    private int _runSeed;
    private float _runTime;
    private int _enemiesSlain;
    private int _damageTaken;
    private int _moneyCollected;
    private int _moneySpent;
    private int _wishesMade;
    private int[] _emberStats = { 0, 0 };
    private StageScenes _lastStage;
    
    // References
    public static GameManager Instance { get; private set; }
    public EndDoor EndDoor { get { return endDoor; } }
    public Player Player { get; set; }
    public Health PlayerHealth => Player.Health;
    public SpellManager SpellManager { get; set; }
    public InventoryUI InventoryUI => inventoryUI;
    public FullScreenEffect FullScreenEffect => fullScreenEffect;
    public PostRunStatsMenuUI PostRunStatsMenuUI => postRunStatsMenuUI;
    public StatsMenu StatsMenu => statsMenu;
    public EquippedUI EquippedUI => equippedUI;
    public StageScenes LastStage => _lastStage;
    public bool SavedToProfile => _savedToProfile;
    public int RunSeed { get => _runSeed; set => _runSeed = value; }
    public bool SaveTimeForStage {  get => _saveTimeForStage; set => _saveTimeForStage = value; }
    
    public CharacterType CharacterType { get; set; }
    public int EnemiesSlain { get => _enemiesSlain; set => _enemiesSlain = value; }
    public int[] EmberStats { get => _emberStats; set => _emberStats = value; }

    public bool PlayerComponentLoaded { get => _playerComponentLoaded;
        set
        {
            _playerComponentLoaded = value;
            equippedUI?.SubscribeToEvents();
            SubscribeToPlayerInputEvents();
            LoadPlayerStatsAndItems();
            ConnectStatUpdates();
        }
    }
    
    public bool InventoryManagerLoaded { get => _inventoryManagerLoaded;
        set
        {
            _inventoryManagerLoaded = value;
            LoadPlayerStatsAndItems();
        }
    }

    private void Awake()
    {
        // Ensure only one instance of the game manager exists globally
        if (Instance && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        // for character already placed in scene
        if (debug)
        {
            AssignPlayerAndReferences(debugPlayerObject);
            SaveSystem.Delete();
            SubscribeToPlayerInputEvents();
            
            // load player's items once these scripts have finished running
            Player.OnStartDone += () => { PlayerComponentLoaded = true; };
           // InventoryManager.Instance.OnStartDone += () => { InventoryManagerLoaded = true; };
            
            // equippedUI?.SubscribeToEvents();
            
            return;
        }
        
        // for character chosen through character select
        if (debugPlayerObject) Destroy(debugPlayerObject);
        if (SaveSystem.SaveDataExists()) SaveSystem.Load();
        if (spawnPoint)
        {
            GameObject playerInst = SpawnPlayer();
            if (mapGenerator) mapGenerator.player = playerInst.GetComponent<Player>();
            
            AssignPlayerAndReferences(playerInst);
            
            // load player's items once these scripts have finished running
            Player.OnStartDone += () => { PlayerComponentLoaded = true; };
            InventoryManager.Instance.OnStartDone += () => { InventoryManagerLoaded = true; };
        }
        
        // equippedUI?.SubscribeToEvents();
        
        _mapGenerator = FindFirstObjectByType<MapGenerator>();
        
        _runTime = Time.time;
    }

    private void Start()
    {
        if (sceneMusic) AudioManager.instance.ChangeMusic(sceneMusic);
    }

    private void AssignPlayerAndReferences(GameObject playerGO)
    {
        Player = playerGO.GetComponent<Player>();
        Player.HealthBar = healthBar;
        Player.ManaBar = manaBar;
    }
    
    // handles event subscription for other scripts that need access to the player's PlayerInput input events 
    private void SubscribeToPlayerInputEvents()
    {
        InputManager input = Player.GetComponent<InputManager>();
        
        input.OnPlayerPressedInventory += inventoryUI.OnInventoryPressed;
        input.OnPlayerPressedCancel += inventoryUI.OnCancelPressed;
    }

    public GameObject SpawnPlayer()
    {
        switch (CharacterType)
        {
            case CharacterType.Base: 
                inventoryUI?.UpdateStatsScreen(baseCharacterInfo.characterStats.health, baseCharacterInfo.characterStats.mana, CharacterType.Base, baseCharacterInfo.giftDescription);
                return Instantiate(baseCharacterPrefab, spawnPoint);
            case CharacterType.Pyromancer: 
                inventoryUI?.UpdateStatsScreen(pyromancerInfo.characterStats.health, pyromancerInfo.characterStats.mana, CharacterType.Pyromancer, pyromancerInfo.giftDescription);
                return Instantiate(pyromancerPrefab, spawnPoint);
            case CharacterType.Hound: 
                inventoryUI?.UpdateStatsScreen(houndInfo.characterStats.health, houndInfo.characterStats.mana, CharacterType.Hound, houndInfo.giftDescription);
                return Instantiate(houndPrefab, spawnPoint);
            case CharacterType.Warden:
                inventoryUI?.UpdateStatsScreen(wardenInfo.characterStats.health, wardenInfo.characterStats.mana, CharacterType.Warden, wardenInfo.giftDescription);
                return Instantiate(wardenPrefab, spawnPoint);
        }

        return null;
    }

    public void ResetStatsAndItems()
    {
        ResetStats();
        
        // Remove items from inventory
        InventoryManager.Instance?.ClearItemData();
        
        // Get character info to add starting items back to inventory
        CharacterInfo characterInfo = baseCharacterInfo;
        switch (CharacterType)
        {
            case CharacterType.Base: characterInfo = baseCharacterInfo; break;
            case CharacterType.Pyromancer: characterInfo = pyromancerInfo; break;
            case CharacterType.Hound: characterInfo = houndInfo; break;
            case CharacterType.Warden: characterInfo = wardenInfo; break;
        }

        if (characterInfo)
        {
            if (characterInfo.startingConsumable1)
            {
                InventoryManager.Instance.AddItem(characterInfo.startingConsumable1, 5);
                InventoryManager.Instance.AddConsumableListItem(Instantiate(listItemPrefab), characterInfo.startingConsumable1);
            }
            if (characterInfo.startingConsumable2)
            {
                InventoryManager.Instance.AddItem(characterInfo.startingConsumable2, 5);
                InventoryManager.Instance.AddConsumableListItem(Instantiate(listItemPrefab), characterInfo.startingConsumable2);
            }
            if (characterInfo.startingSpell1)
            {
                // InventoryManager.Instance.AddItem(characterInfo.startingSpell1, 0);
                InventoryManager.Instance.AddSpellListItem(Instantiate(listItemPrefab), characterInfo.startingSpell1);
            }
            if (characterInfo.startingSpell2)
            {
                // InventoryManager.Instance.AddItem(characterInfo.startingSpell2, 0);
                InventoryManager.Instance.AddSpellListItem(Instantiate(listItemPrefab), characterInfo.startingSpell2);
            }
        }
        
        // Reset health and mana values
        Player?.UpdateHealthAndMana();
        
        // Reset money counter
        InventoryManager.Instance?.UpdateMoney(-InventoryManager.Instance.GetMoneyCount());
    }

    private void ResetStats()
    {
        _enemiesSlain = 0;
        _damageTaken = 0;
        _moneyCollected = 0;
        _moneySpent = 0;
        _wishesMade = 0;
        _runSeed = 0;
        _runTime = 0;
        _resetTime = true;
        _saveTimeForStage = true;
    }

    public void LoadPlayerStatsAndItems()
    {
        if (!_playerComponentLoaded || !_inventoryManagerLoaded) return;
        
        SaveSystem.Load();
    }

    public void Save(ref SessionData data, ref GameSaveData gameSaveData)
    {
        data.characterType = CharacterType;
        data.enemiesSlain = _enemiesSlain;
        data.damageTaken = _damageTaken;
        data.moneyCollected = _moneyCollected;
        data.moneySpent = _moneySpent;
        data.wishesMade = _wishesMade;
        if (_mapGenerator)
        {
            data.currentStage = _mapGenerator.Level;
            Debug.Log($"map gen seed: {_mapGenerator.Seed}");
            _runSeed = _mapGenerator.Seed;
            
        }
        // Time recorded when scene marked as such and on final call to save when an exit door is reached
        if (recordTimeInScene && _saveTimeForStage)
        {
            if (_resetTime)
            {
                data.runTime = 0;
                _resetTime = false;
            }
            else
            {
                float timeToAdd = Time.time - _runTime;
                data.runTime += timeToAdd;
            }
            _saveTimeForStage = false;
        }
        if (!data.savedToProfile && (_playerDied || recordSuccessfulRun))
        {
            SaveRunStatsToProfile(ref data, ref gameSaveData, !_playerDied);
            recordSuccessfulRun = false;
        }
        data.lastStage = nextStage;
        data.runSeed = _runSeed;
    }

    private void SaveRunStatsToProfile(ref SessionData data, ref GameSaveData gameSaveData, bool successful)
    {
        // run stats
        gameSaveData.attemptedRuns++;
        
        if (successful)
        {
            switch (CharacterType)
            {
                case CharacterType.Warden: gameSaveData.wardenSuccesses++; break;
                case CharacterType.Pyromancer: gameSaveData.pyromancerSuccesses++; break;
                case CharacterType.Hound: gameSaveData.houndSuccesses++; break;
            }

            // gameSaveData.totalEmbersDeposited += data.embersDeposited; // TODO: fix this stat
        }

        gameSaveData.totalPlayTime += data.runTime;
        
        // misc stats 
        gameSaveData.totalEnemiesSlain += data.enemiesSlain;
        gameSaveData.totalDamageTaken += data.damageTaken;
        gameSaveData.totalMoneyCollected += data.moneyCollected;
        gameSaveData.totalMoneySpent += data.moneySpent;
        gameSaveData.totalEnemiesSlain += data.enemiesSlain;
        gameSaveData.totalWishesMade += data.wishesMade;
        
        data.savedToProfile = true;
    }

    public void Load(ref SaveSystem.SaveData data)
    {
        CharacterType = data.sessionData.characterType;
        _enemiesSlain = data.sessionData.enemiesSlain;
        _damageTaken = data.sessionData.damageTaken;
        _moneyCollected = data.sessionData.moneyCollected;
        _moneySpent = data.sessionData.moneySpent;
        _wishesMade = data.sessionData.wishesMade;
        _runSeed = data.sessionData.runSeed;
        _currentStage = data.sessionData.currentStage;
        // load for runTime unnecessary since it gets overridden to capture current time
        _emberStats[0] = data.playerData.emberAmt;
        _emberStats[1] = data.gameSaveData.totalEmbersDeposited;
        _lastStage = data.sessionData.lastStage;
        _savedToProfile = data.sessionData.savedToProfile;
    }

    private void ConnectStatUpdates()
    {
        // Enemies slain updated through setter
        PlayerHealth.OnDamageTaken += properties => { _damageTaken += properties.amount; };
        InventoryManager.Instance.OnMoneyUpdated += updateAmt =>
        {
            if (updateAmt > 0) _moneyCollected += updateAmt;
            else _moneySpent += -updateAmt;
        };
        Player.OnWishMade += () => { _wishesMade++; };

        PlayerHealth.OnDeath += DeathSequence;
    }

    private void DeathSequence()
    {
        _playerDied = true;
        _saveTimeForStage = true;
        nextStage = StageScenes.END;
        SaveSystem.Save();
        SaveSystem.Load();
        postRunStatsMenuUI.ShowMenu("YOU FOUND YOUR DEMISE...");
    }

    public void WinSequence(string endingMessage)
    {
        nextStage = StageScenes.END;
        SaveSystem.Save();
        SaveSystem.Load();
        postRunStatsMenuUI.ShowMenu(endingMessage);
    }
}

public enum CharacterType
{
    Base,
    Pyromancer,
    Hound,
    Warden
}

[System.Serializable]
public struct SessionData
{
    public CharacterType characterType;
    public string currentStage;
    public int runSeed;
    public float runTime; // TODO: fix incorrect time values being stored
    public int enemiesSlain;
    public int damageTaken;
    public int moneyCollected;
    public int moneySpent;
    public int wishesMade;
    public StageScenes lastStage;
    public bool savedToProfile;
}

[System.Serializable]
public struct GameSaveData
{
    // run stats
    public int attemptedRuns;
    public int wardenSuccesses;
    public int pyromancerSuccesses;
    public int houndSuccesses;
    public int totalEmbersDeposited;
    public float totalPlayTime;

    // miscellaneous stats
    public int totalEnemiesSlain;
    public int totalDamageTaken;
    public int totalMoneyCollected;
    public int totalMoneySpent;
    public int totalWishesMade;
}