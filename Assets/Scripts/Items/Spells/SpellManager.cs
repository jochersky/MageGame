using System;
using System.Collections;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpellManager : MonoBehaviour
{
    [SerializeField] private int maxMana = 100;
    [SerializeField] private float manaRegenTime;
    [SerializeField] private int manaRegenRate;
    [SerializeField] private Transform spellCastTransform;
    [SerializeField] private Transform spellParentTransform;
    [SerializeField] private PassiveSpellAffects passiveSpellAffects;
    [SerializeField] private LineOfSightSensor lineOfSightSensor;
    [SerializeField] private ProjectileManager projectileManager;
    public GameObject enemyInRange;
    
    [SerializeField] private bool debug = true;
    [SerializeField] private SpellConfig spell1;
    [SerializeField] private SpellConfig spell2;
    
    private PlayerStateMachine _psm;
    private FullScreenEffect _fullScreenEffect;
    private LayerMask _layerMask;

    public SpellConfig spellConfig1;
    private bool castingSpell1;
    private bool _spell1Part1Casted;

    public SpellConfig spellConfig2;
    private bool castingSpell2;
    private bool _spell2Part1Casted;

    public int _mana;
    private float _manaRegenTimer;
    private bool _canConsumeGibs;
    
    public int MaxMana { get => maxMana; set => maxMana = value; }

    public int Mana
    {
        get => _mana;
        set
        {
            _mana = value;
            OnManaChanged?.Invoke(value);
        }
    }

    public delegate void MaxManaChanged(int newMax);
    public event MaxManaChanged OnMaxManaChanged;
    public delegate void ManaChange(int newMana);
    public event ManaChange OnManaChanged;

    public delegate void Spell1Casted(float cooldown);
    public event Spell1Casted OnSpell1Casted;
    public delegate void Spell2Casted(float cooldown);
    public event Spell2Casted OnSpell2Casted;
    
    void Start()
    {
        _psm = GetComponent<PlayerStateMachine>();
        _layerMask = LayerMask.GetMask("Environment");
        
        if (debug) passiveSpellAffects.ClearAffects();
        
        EquipSpell1(spell1);
        EquipSpell2(spell2);
    }

    private void Update()
    {
        if (spellConfig1 && spellConfig1.strategy) spellConfig1.strategy.Tick(Time.deltaTime);
        if (spellConfig2 && spellConfig2.strategy) spellConfig2.strategy.Tick(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        HandleManaRegen();
        enemyInRange = lineOfSightSensor.GetNextTarget();
    }

    private void HandleManaRegen()
    {
        if (manaRegenTime <= 0) return;
        
        _manaRegenTimer += Time.fixedDeltaTime;
        if (_manaRegenTimer >= manaRegenTime)
        {
            _manaRegenTimer = 0;
            UpdateMana(manaRegenRate);
        }
    }

    public void UpdateMana(int amount)
    {
        Mana = Mathf.Clamp(_mana + amount, 0, maxMana);
    }

    public void UpdateMaxMana(int amount)
    {
        maxMana = amount;
        if (_mana > maxMana)
        {
            Mana = amount;
        }
        
        OnMaxManaChanged?.Invoke(maxMana);
    }

    public int AddSpell(SpellConfig spellConfig)
    {
        int spellEquipped = 0;
        
        if (!spellConfig1)
        {
            EquipSpell1(spellConfig);
            spellEquipped = 1;
        }
        else if (!spellConfig2)
        { 
            EquipSpell2(spellConfig);
            spellEquipped = 2;
        }
        
        return spellEquipped;
    }

    public void EquipSpell1(SpellConfig spellConfig)
    {
        UnequipSpell1();
        spellConfig1 = spellConfig;
        
        if (!spellConfig) return;
        
        SpellStrategy strategy = spellConfig1.strategy;
        if (strategy)
        {
            spellConfig1.strategy.Equip();
            spellConfig1.strategy.Equip(_psm);
            spellConfig1.strategy.Equip(this, _psm);
        }
        
        PassiveEffectsStrategy effectsStrategy = spellConfig1.effectsStrategy;
        if (effectsStrategy)
        {
            effectsStrategy.AddSpellAffects(passiveSpellAffects);
            effectsStrategy.SubscribeConditions(_psm);
        }
    }

    public void EquipSpell2(SpellConfig spellConfig)
    {
        UnequipSpell2();
        spellConfig2 = spellConfig;
        
        if (!spellConfig) return;
        
        SpellStrategy strategy = spellConfig2.strategy;
        if (strategy)
        {
            spellConfig2.strategy.Equip();
            spellConfig2.strategy.Equip(_psm);
            spellConfig2.strategy.Equip(this, _psm);
        }
        
        PassiveEffectsStrategy effectsStrategy = spellConfig2.effectsStrategy;
        if (effectsStrategy)
        {
            effectsStrategy.AddSpellAffects(passiveSpellAffects);
            effectsStrategy.SubscribeConditions(_psm);
        }
    }

    public void UnequipSpell1()
    {
        if (!spellConfig1) return;
        
        if (spellConfig1.strategy) spellConfig1.strategy.Unequip();
        if (spellConfig1.effectsStrategy)
        {
            spellConfig1.effectsStrategy.RemoveSpellAffects(passiveSpellAffects);
            spellConfig1.effectsStrategy.UnsubscribeConditions(_psm);
        }

        spellConfig1 = null;
    }
    
    public void UnequipSpell2()
    {
        if (!spellConfig2) return;
        
        if (spellConfig2.strategy) spellConfig2.strategy.Unequip();
        if (spellConfig2.effectsStrategy)
        {
            spellConfig2.effectsStrategy.RemoveSpellAffects(passiveSpellAffects);
            spellConfig2.effectsStrategy.UnsubscribeConditions(_psm);
        }
        
        spellConfig2 = null;
    }

    public void OnSpell1Pressed(InputAction.CallbackContext context)
    {
        if (context.performed || context.canceled || _psm.IsDead || castingSpell1 || !spellConfig1 || !spellConfig1.strategy) return;
        
        if (spellConfig1.manaCost > _mana) return;

        // two-part-cast spells should only use one cast worth of mana
        if (spellConfig1.twoPartCast)
        {
            if (!_spell1Part1Casted)
            {
                _spell1Part1Casted = true;
                UpdateMana(-spellConfig1.manaCost);
            }
            else
            {
                _spell1Part1Casted = false;
            }
        }
        else
        {
            UpdateMana(-spellConfig1.manaCost);
        }
        
        // Player will get hit by their own spell if they cast it towards a wall
        Vector2 dir = spellCastTransform.position - transform.position;
        Debug.DrawRay(transform.position, dir, Color.red, 5);
        if (spellConfig1.changePositionOnObstruction && Physics2D.Raycast(transform.position, dir, dir.magnitude, _layerMask)) 
            spellConfig1.strategy.CastSpell(spellCastTransform, _psm.gameObject.transform.position);
        else if (spellConfig1.spawnsProjectile)
        {
            if (projectileManager.MaxProjectiles)
            {
                UpdateMana(spellConfig1.manaCost);
                return;
            }
            
            GameObject projectile = spellConfig1.strategy.CastSpell(spellCastTransform, spellCastTransform.position);
            projectileManager.AddProjectile(projectile);
            if (projectile.TryGetComponent<IProjectile>(out IProjectile projectileComponent)) projectileComponent.Initialize(lineOfSightSensor, projectileManager);
        }
        else 
            spellConfig1.strategy.CastSpell(spellCastTransform, spellCastTransform.position);
        
        StartCoroutine(WaitBeforeCastingSpell1Again());
    }
    
    public void OnSpell2Pressed(InputAction.CallbackContext context)
    {
        if (context.performed || context.canceled || _psm.IsDead || castingSpell2 || !spellConfig2 || !spellConfig2.strategy) return;
        
        if (spellConfig2.manaCost > _mana) return;
        
        // two-part-cast spells should only use one cast worth of mana
        if (spellConfig2.twoPartCast)
        {
            if (!_spell2Part1Casted)
            {
                _spell2Part1Casted = true;
                UpdateMana(-spellConfig2.manaCost);
            }
            else
            {
                _spell2Part1Casted = false;
            }
        }
        else
        {
            UpdateMana(-spellConfig2.manaCost);
        }
        
        // Player will get hit by their own spell if they cast it towards a wall
        Vector2 dir = spellCastTransform.position - transform.position;
        if (spellConfig2.changePositionOnObstruction && Physics2D.Raycast(transform.position, dir, dir.magnitude, _layerMask)) 
            spellConfig2.strategy.CastSpell(spellCastTransform, _psm.gameObject.transform.position);
        else if (spellConfig2.spawnsProjectile)
        {
            if (projectileManager.MaxProjectiles)
            {
                UpdateMana(spellConfig1.manaCost);
                return;
            }
            
            GameObject projectile = spellConfig2.strategy.CastSpell(spellCastTransform, spellCastTransform.position);
            projectileManager.AddProjectile(projectile);
            if (projectile.TryGetComponent<IProjectile>(out IProjectile projectileComponent)) projectileComponent.Initialize(lineOfSightSensor, projectileManager);
        }
        else 
            spellConfig2.strategy.CastSpell(spellCastTransform, spellCastTransform.position);
        
        StartCoroutine(WaitBeforeCastingSpell2Again());
    }

    public void StartVignetteEffect(Color color, float duration)
    {
        if (!_fullScreenEffect) _fullScreenEffect = GameManager.Instance.FullScreenEffect;
        _fullScreenEffect.StartScreenEffect(color, duration);
    }
    
    private IEnumerator WaitBeforeCastingSpell1Again()
    {
        castingSpell1 = true;
        OnSpell1Casted?.Invoke(spellConfig1.cooldown);
        yield return new WaitForSeconds(spellConfig1.cooldown);
        castingSpell1 = false;
    }
    
    private IEnumerator WaitBeforeCastingSpell2Again()
    {
        castingSpell2 = true;
        OnSpell2Casted?.Invoke(spellConfig2.cooldown);
        yield return new WaitForSeconds(spellConfig2.cooldown);
        castingSpell2 = false;
    }
    
    public IEnumerator CancelSpellAfterDuration(float duration, SpellStrategy spellStrategy)
    {
        yield return new WaitForSeconds(duration);
        spellStrategy.Cancel();
    }
}
