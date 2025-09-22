using UnityEngine;

/// Solid comb block that breaks when the player's total speed
/// is at least 3/4 of max speed (per GDD).
/// Why collision and not trigger? :
/// - Solid collision gives reliable walls.

[RequireComponent(typeof(Collider2D))]
public class CombBlock : MonoBehaviour
{
    [Tooltip("Mark true on the upper row of a subsection ceiling.")]
    public bool topLayer = false;

    private GameConfig C => GameManager.I != null ? GameManager.I.config : null;

    private void Reset()
    {
        // Ensure a solid collider.
        var col = GetComponent<Collider2D>();
        col.isTrigger = false;
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (C == null) return;

        var player = col.collider.GetComponentInParent<PlayerController>();
        if (player == null) return;

        var rb = player.GetComponent<Rigidbody2D>();
        float speed    = rb.linearVelocity.magnitude;                  // total speed (m/s in tiles/sec)
        float required = C.maxMoveSpeed * C.blockBreakSpeedFactor;     // 0.75 × max

        if (speed >= required)
        {
            Destroy(gameObject);
        }
        else
        {
            // Not fast enough → muted bounce using wall damping.
            Vector2 n = col.contacts[0].normal;
            player.Bounce(n, stingerVsStinger: false);
        }
    }
}
