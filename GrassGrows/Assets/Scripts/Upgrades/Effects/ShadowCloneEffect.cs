using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowCloneEffect : MonoBehaviour
{
    [Header("Shadow Clone")]
    private float followDelay = 0.4f;
    public float damageFraction = 0.5f;
    public GameObject cloneVisual;

    private PlayerController player;
    private GameObject clone;

    private Animator playerRootAnimator;
    private Animator playerChildAnimator;

    private Animator cloneRootAnimator;
    private Animator cloneChildAnimator;

    private SpriteRenderer[] playerSprites;
    private SpriteRenderer[] cloneSprites;

    private readonly List<FrameSnapshot> history = new List<FrameSnapshot>();
    private readonly List<DelayedEvent> delayedEvents = new List<DelayedEvent>();
    private HashSet<Collider2D> cloneDashAlreadyHit = new HashSet<Collider2D>();

    private class FrameSnapshot
    {
        public float time;
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;

        public AnimatorSnapshot rootAnimation;
        public AnimatorSnapshot childAnimation;

        public Sprite[] sprites;
        public bool[] flipX;
        public bool[] flipY;
    }

    private class AnimatorSnapshot
    {
        public float speed;
        public int[] stateHashes;
        public float[] normalizedTimes;
        public float[] layerWeights;
        public ParameterSnapshot[] parameters;
    }

    private struct ParameterSnapshot
    {
        public int hash;
        public AnimatorControllerParameterType type;

        public float floatValue;
        public int intValue;
        public bool boolValue;
    }

    private class DelayedEvent
    {
        public float time;
        public Vector2Int cell;
        public bool isDashStart;
        public bool isDashCell;
    }

    private void Awake()
    {
        player = GetComponent<PlayerController>();

        // Root Animator is on the PlayerController object.
        playerRootAnimator = GetComponent<Animator>();

        // Find the separate Animator in the children.
        playerChildAnimator = FindChildAnimator(transform, playerRootAnimator);
    }

    private void OnEnable()
    {
        if (!player)
            return;

        player.onAttackCellHit += OnAttackCellHit;
        player.onDashed += OnDashStarted;
        player.onDashCellPassed += OnDashCellPassed;

        CreateClone();
    }

    private void OnDisable()
    {
        if (player)
        {
            player.onAttackCellHit -= OnAttackCellHit;
            player.onDashed -= OnDashStarted;
            player.onDashCellPassed -= OnDashCellPassed;
        }

        DestroyClone();
    }

    private void OnDestroy()
    {
        DestroyClone();
    }

    public void Configure(float damageFraction, GameObject visual)
    {
        this.damageFraction = damageFraction;

        if (cloneVisual != visual)
        {
            cloneVisual = visual;
            CreateClone();
        }
    }

    private Animator FindChildAnimator(Transform parent, Animator rootAnimator)
    {
        Animator[] animators = parent.GetComponentsInChildren<Animator>(true);

        foreach (Animator animator in animators)
        {
            if (animator != rootAnimator)
                return animator;
        }

        return null;
    }

    private void CreateClone()
    {
        if (!isActiveAndEnabled || !cloneVisual || !player)
            return;

        DestroyClone();

        clone = Instantiate(
            cloneVisual,
            transform.position,
            transform.rotation
        );

        clone.name = "Shadow Clone";

        // Find the clone's Animators using the same hierarchy.
        cloneRootAnimator = clone.GetComponent<Animator>();

        cloneChildAnimator = FindChildAnimator(
            clone.transform,
            cloneRootAnimator
        );

        playerSprites = GetComponentsInChildren<SpriteRenderer>(true);
        cloneSprites = clone.GetComponentsInChildren<SpriteRenderer>(true);

        history.Clear();
        delayedEvents.Clear();
    }

    private void DestroyClone()
    {
        if (clone)
            Destroy(clone);

        clone = null;

        cloneRootAnimator = null;
        cloneChildAnimator = null;

        history.Clear();
        delayedEvents.Clear();
    }

    private void LateUpdate()
    {
        if (!clone || !player || Time.timeScale <= 0f)
            return;

        // Record the player's current position and animations.
        history.Add(CaptureFrame());

        float targetTime = Time.time - Mathf.Max(0f, followDelay);

        // Find the frame from the desired time in the past.
        FrameSnapshot delayedFrame = history[0];

        for (int i = 0; i < history.Count; i++)
        {
            if (history[i].time <= targetTime)
                delayedFrame = history[i];
            else
                break;
        }

        ApplyFrame(delayedFrame);

        ProcessDelayedEvents(targetTime);

        // Remove old frames that are no longer needed.
        while (history.Count > 2 && history[1].time < targetTime)
            history.RemoveAt(0);
    }

    private FrameSnapshot CaptureFrame()
    {
        FrameSnapshot frame = new FrameSnapshot();

        frame.time = Time.time;

        frame.position = transform.position;
        frame.rotation = transform.rotation;
        frame.scale = transform.localScale;

        frame.rootAnimation = CaptureAnimator(playerRootAnimator);
        frame.childAnimation = CaptureAnimator(playerChildAnimator);

        frame.sprites = new Sprite[playerSprites.Length];
        frame.flipX = new bool[playerSprites.Length];
        frame.flipY = new bool[playerSprites.Length];

        for (int i = 0; i < playerSprites.Length; i++)
        {
            if (!playerSprites[i])
                continue;

            frame.sprites[i] = playerSprites[i].sprite;
            frame.flipX[i] = playerSprites[i].flipX;
            frame.flipY[i] = playerSprites[i].flipY;
        }

        return frame;
    }

    private AnimatorSnapshot CaptureAnimator(Animator animator)
    {
        if (!animator || !animator.runtimeAnimatorController)
            return null;

        AnimatorSnapshot snapshot = new AnimatorSnapshot();

        snapshot.speed = animator.speed;

        int layers = animator.layerCount;

        snapshot.stateHashes = new int[layers];
        snapshot.normalizedTimes = new float[layers];
        snapshot.layerWeights = new float[layers];

        for (int i = 0; i < layers; i++)
        {
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(i);

            snapshot.stateHashes[i] = state.fullPathHash;
            snapshot.normalizedTimes[i] = state.normalizedTime;
            snapshot.layerWeights[i] = animator.GetLayerWeight(i);
        }

        AnimatorControllerParameter[] parameters = animator.parameters;

        List<ParameterSnapshot> values = new List<ParameterSnapshot>();

        foreach (AnimatorControllerParameter parameter in parameters)
        {
            ParameterSnapshot value = new ParameterSnapshot();

            value.hash = parameter.nameHash;
            value.type = parameter.type;

            switch (parameter.type)
            {
                case AnimatorControllerParameterType.Float:
                    value.floatValue = animator.GetFloat(parameter.nameHash);
                    break;

                case AnimatorControllerParameterType.Int:
                    value.intValue = animator.GetInteger(parameter.nameHash);
                    break;

                case AnimatorControllerParameterType.Bool:
                    value.boolValue = animator.GetBool(parameter.nameHash);
                    break;

                case AnimatorControllerParameterType.Trigger:
                    continue;
            }

            values.Add(value);
        }

        snapshot.parameters = values.ToArray();

        return snapshot;
    }

    private void ApplyFrame(FrameSnapshot frame)
    {
        if (frame == null || !clone)
            return;

        clone.transform.position = frame.position;
        clone.transform.rotation = frame.rotation;
        clone.transform.localScale = frame.scale;

        ApplyAnimator(cloneRootAnimator, frame.rootAnimation);
        ApplyAnimator(cloneChildAnimator, frame.childAnimation);

        // Copy the exact sprite frames and facing direction.
        int count = Mathf.Min(cloneSprites.Length, frame.sprites.Length);

        for (int i = 0; i < count; i++)
        {
            if (!cloneSprites[i])
                continue;

            cloneSprites[i].sprite = frame.sprites[i];
            cloneSprites[i].flipX = frame.flipX[i];
            cloneSprites[i].flipY = frame.flipY[i];
        }
    }

    private void ApplyAnimator(Animator animator, AnimatorSnapshot snapshot)
    {
        if (!animator || snapshot == null)
            return;

        animator.speed = snapshot.speed;

        foreach (ParameterSnapshot parameter in snapshot.parameters)
        {
            switch (parameter.type)
            {
                case AnimatorControllerParameterType.Float:
                    animator.SetFloat(parameter.hash, parameter.floatValue);
                    break;

                case AnimatorControllerParameterType.Int:
                    animator.SetInteger(parameter.hash, parameter.intValue);
                    break;

                case AnimatorControllerParameterType.Bool:
                    animator.SetBool(parameter.hash, parameter.boolValue);
                    break;
            }
        }

        for (int i = 0; i < snapshot.stateHashes.Length; i++)
        {
            animator.SetLayerWeight(i, snapshot.layerWeights[i]);

            if (snapshot.stateHashes[i] != 0)
            {
                animator.Play(
                    snapshot.stateHashes[i],
                    i,
                    snapshot.normalizedTimes[i]
                );
            }
        }
    }

    // ---------- Attack replay ----------

    private void OnAttackCellHit(Vector2Int cell)
    {
        DelayedEvent delayed = new DelayedEvent();

        delayed.time = Time.time;
        delayed.cell = cell;

        delayedEvents.Add(delayed);
    }

    private void OnDashStarted(Vector2Int from, Vector2Int to)
    {
        DelayedEvent delayed = new DelayedEvent();

        delayed.time = Time.time;
        delayed.isDashStart = true;

        delayedEvents.Add(delayed);
    }

    private void OnDashCellPassed(Vector2Int cell)
    {
        DelayedEvent delayed = new DelayedEvent();

        delayed.time = Time.time;
        delayed.cell = cell;
        delayed.isDashCell = true;

        delayedEvents.Add(delayed);
    }

    private void ProcessDelayedEvents(float targetTime)
    {
        int i = 0;

        while (i < delayedEvents.Count)
        {
            DelayedEvent delayed = delayedEvents[i];

            if (delayed.time > targetTime)
            {
                i++;
                continue;
            }

            delayedEvents.RemoveAt(i);

            if (delayed.isDashStart)
            {
                cloneDashAlreadyHit.Clear();
            }
            else if (delayed.isDashCell)
            {
                HitCloneCell(
                    delayed.cell,
                    cloneDashAlreadyHit,
                    GetCloneDamage(player.dashDamage)
                );
            }
            else
            {
                ReplayAttackCell(delayed.cell);
            }
        }
    }

    private int GetCloneDamage(int originalDamage)
    {
        return Mathf.Max(
            1,
            Mathf.RoundToInt(originalDamage * damageFraction)
        );
    }

    private void ReplayAttackCell(Vector2Int cell)
    {
        if (!player || !player.board || !clone)
            return;

        // Spawn the clone's attack effect.
        if (player.attackEffectPrefab)
        {
            Vector3 position = player.board.CellToWorld(
                cell,
                player.attackEffectPrefab.transform.position.z
            );

            GameObject fx = Instantiate(
                player.attackEffectPrefab,
                position,
                Quaternion.identity
            );

            Destroy(fx, 1f);
        }

        // Independently check for enemies during the clone's attack window.
        StartCoroutine(CloneAttackWindow(cell));
    }

    private IEnumerator CloneAttackWindow(Vector2Int cell)
    {
        HashSet<Collider2D> alreadyHit = new HashSet<Collider2D>();

        float t = 0f;

        do
        {
            HitCloneCell(cell, alreadyHit, GetCloneDamage(player.attackDamage));

            t += Time.deltaTime;

            yield return null;

        } while (t < player.attackActive);
    }

    private void HitCloneCell(
        Vector2Int cell,
        HashSet<Collider2D> alreadyHit,
        int damage)
    {
        if (!player || !player.board || !clone)
            return;

        Vector2 size = Vector2.one * player.board.cellSize * 0.8f;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            player.board.CellToWorld(cell),
            size,
            0f,
            player.enemyMask
        );

        foreach (Collider2D h in hits)
        {
            if (!h || !alreadyHit.Add(h))
                continue;

            if (h.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.Hit(clone.transform.position, damage);
            }
        }
    }
}

