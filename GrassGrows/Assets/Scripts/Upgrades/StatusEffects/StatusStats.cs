
using System;
using UnityEngine;

public enum StatusStat
{
    BleedDamage,
    MaxBleedStacks,
    PoisonDamage,
    PoisonDuration,
    FreezeDuration,
    FrostBuildup,
    ShatterDamage,
    ShatterRadius
}

// Shared stats for Bleed, Poison and Frost.
public class StatusStats : MonoBehaviour
{
    public static StatusStats Instance { get; private set; }

    [Header("Bleed: burst damage each time the enemy moves")]
    public int bleedBaseDamage = 4;
    public int bleedBaseMaxStacks = 5;

    [Header("Poison: damage over time, ignores movement")]
    public int poisonBaseDamage = 2;
    public float poisonTickInterval = 1f;
    public float poisonBaseDuration = 6f;

    [Header("Frost: builds up, slows, then freezes")]
    public float frostThreshold = 100f;
    [Tooltip("Frost (and the slow) fades this long after the last frost hit")]
    public float frostWindow = 3f;
    [Range(0f, 0.9f)] public float maxFrostSlow = 0.6f;
    public float baseFreezeDuration = 1.5f;
    [Tooltip("After thawing, an enemy can't gain frost for this long")]
    public float refreezeCooldown = 2f;
    public int shatterBaseDamage = 10;
    public int shatterBaseRadius = 1;

    [Header("Sources owned (set by upgrades)")]
    public bool hasBleed;
    public bool hasPoison;
    public bool hasFrost;

    [Header("Optional visuals")]
    public GameObject bleedEffect;
    public GameObject poisonEffect;
    public GameObject frozenEffect;
    public GameObject shatterEffect;
    public AudioClip shatterSFX;

    private readonly float[] bonus =
        new float[Enum.GetValues(typeof(StatusStat)).Length];

    private PlayerController player;

    private float B(StatusStat s) => bonus[(int)s];

    public void AddBonus(StatusStat s, float amount)
    {
        bonus[(int)s] += amount;
    }

    public int BleedDamage =>
        Mathf.Max(1, bleedBaseDamage +
        Mathf.RoundToInt(B(StatusStat.BleedDamage)));

    public int BleedMaxStacks =>
        Mathf.Max(1, bleedBaseMaxStacks +
        Mathf.RoundToInt(B(StatusStat.MaxBleedStacks)));

    public int PoisonDamage =>
        Mathf.Max(1, poisonBaseDamage +
        Mathf.RoundToInt(B(StatusStat.PoisonDamage)));

    public float PoisonDuration =>
        Mathf.Max(0.5f, poisonBaseDuration +
        B(StatusStat.PoisonDuration));

    public float FreezeDuration =>
        Mathf.Max(0.3f, baseFreezeDuration +
        B(StatusStat.FreezeDuration));

    public float FrostBuildupMultiplier =>
        Mathf.Max(0.1f, 1f + B(StatusStat.FrostBuildup));

    public int ShatterDamage =>
        Mathf.Max(1, shatterBaseDamage +
        Mathf.RoundToInt(B(StatusStat.ShatterDamage)));

    public int ShatterRadius =>
        Mathf.Clamp(shatterBaseRadius +
        Mathf.RoundToInt(B(StatusStat.ShatterRadius)), 1, 3);

    private void Awake()
    {
        Instance = this;
        player = GetComponent<PlayerController>();
    }

    private void OnEnable() => Enemy.AnyEnemyDied += OnEnemyDied;

    private void OnDisable() => Enemy.AnyEnemyDied -= OnEnemyDied;

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public static StatusStats GetOrAdd(PlayerController p)
    {
        if (!p.TryGetComponent(out StatusStats stats))
            stats = p.gameObject.AddComponent<StatusStats>();

        return stats;
    }

    private void OnEnemyDied(Enemy e)
    {
        if (!player || !e ||
            !e.TryGetComponent<EnemyStatus>(out var status) ||
            !status.IsFrozen)
            return;

        Vector2Int c = player.board.WorldToCell(e.transform.position);

        if (AudioManager.Instance)
            AudioManager.Instance.PlaySound(shatterSFX, 0.85f, 0.08f);

        UpgradeEffectUtility.DamageArea(
            player, c, ShatterRadius, ShatterDamage);

        UpgradeEffectUtility.SpawnShockwave(
            player, c, shatterEffect);
    }
}
