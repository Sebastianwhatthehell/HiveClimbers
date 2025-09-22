using UnityEngine;

/// GameConfig is the single, asset based source of truth for Hive Climbers tuning.
/// Why ScriptableObject (vs MonoBehaviour singleton)?
/// - one file reused by all scenes/prefabs; no scene order issues.
/// - easy to swap configs (e.g., Challenge Mode, balance passes) without code changes.

[CreateAssetMenu(menuName = "HiveClimbers/GameConfig", fileName = "GameConfig")]
public class GameConfig : ScriptableObject
{
    // ---------------- Core (from GDD / Values) ----------------

    [Header("Core (Values)")]
    [Min(1)] public int numberOfLevels = 10;

    [Min(0)] public int playerExtraLives = 3;

    [Tooltip("Tiles per second. Values block specifies 1 tile/s.")]
    [Min(0f)] public float maxMoveSpeed = 4f; // tiles/s

    [Tooltip("Speed fraction required to break a comb block (3/4 in GDD).")]
    [Range(0f, 2f)] public float blockBreakSpeedFactor = 0.75f;

    [Min(0)] public int maxEnemiesPerSubsection = 10;

    [Min(1)] public int bossHealth = 3;

    // ---------------- Physics (used by PlayerController) ----------------

    [Header("Physics")]
    [Tooltip("Vertical impulse applied per flap (in tiles/sec).")]
    [Min(0f)] public float flapImpulse = 2.0f;

    [Tooltip("Horizontal impulse when holding L/R during a flap.")]
    [Min(0f)] public float horizontalImpulse = 2.0f;

    [Tooltip("Downward acceleration applied manually (tiles/sec^2) for 'weak gravity'.")]
    [Min(0f)] public float gravity = 3.5f;

    [Tooltip("Air damping factor for momentum (higher = more damping).")]
    [Min(0f)] public float airFriction = 0.8f;

    [Tooltip("Energy kept after wall/enemy-body bounces (0..1).")]
    [Range(0f, 1f)] public float wallBounceDampen = 0.6f;

    [Tooltip("Energy kept after stinger-vs-stinger bounces (0..1). 1 = full bounce.")]
    [Range(0f, 1f)] public float stingerBounceDampen = 1.0f;

    // ---------------- Timings ----------------

    [Header("Invincibility & Timings")]
    [Min(0f)] public float respawnInvincibleTime = 1.2f;

    [Min(0f)] public float sectionRevealFreeze = 0.8f;

    [Min(0f)] public float cameraScrollTime = 1.2f;

    // ---------------- Scoring ----------------

    [Header("Scoring")]
    public int scoreWorkerBee   = 200;
    public int scoreCaretakerBee = 200;
    public int scoreLarva        = 200;
    public int scoreGuardBee     = 300;
    public int scoreHoneyBee     = 100;
    public int scoreHoneyAir     = 500;
    public int scoreHoneyGround  = 200;
    public int scoreEvilQueen    = 10000;

    // ---------------- Validation ----------------

    private void OnValidate()
    {
        // Keep horizontal impulse equal to vertical.
        horizontalImpulse = flapImpulse;

        // Clamp dampers..just in case
        wallBounceDampen   = Mathf.Clamp01(wallBounceDampen);
        stingerBounceDampen = Mathf.Clamp01(stingerBounceDampen);
    }
}
