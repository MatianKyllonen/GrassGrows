using UnityEngine;

public class MomentumEffect : MonoBehaviour
{
    private PlayerController player;
    private float perStep = 0.06f, resetDelay = 0.35f;
    private int maxSteps = 5;

    private Vector2Int lastDir;
    private int count;
    private float lastStepTime;

    private void Awake() => player = GetComponent<PlayerController>();
    private void OnEnable() { if (player) player.onStepFinished += OnStep; }
    private void OnDisable() { if (player) player.onStepFinished -= OnStep; }

    public void Configure(float perStep, int maxSteps, float resetDelay)
    {
        this.perStep = perStep;
        this.maxSteps = maxSteps;
        this.resetDelay = resetDelay;
    }

    private void OnStep(Vector2Int from, Vector2Int to)
    {
        Vector2Int dir = to - from;
        bool continuing = count > 0 && dir == lastDir && Time.time - lastStepTime <= resetDelay;

        count = continuing ? count + 1 : 1;
        lastDir = dir;
        lastStepTime = Time.time;
        ApplyBonus();
    }

    private void Update()
    {
        if (count > 0 && Time.time - lastStepTime > resetDelay)
        {
            count = 0;
            ApplyBonus();
        }
    }

    private void ApplyBonus()
    {
        int steps = Mathf.Clamp(count - 1, 0, maxSteps);
        player.SetSpeedModifier(this, 1f + steps * perStep);
    }
}
