using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{

    // We bind directly to actions from an InputActionAsset. We use the InputActionAsset that came with creating the game project.
    [Header("Input (drop your InputActionAsset here)")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Player";
    [SerializeField] private string flapActionName = "Flap";
    [SerializeField] private string turnActionName = "Turn";
    [SerializeField] private string pauseActionName = "Pause";

    private InputAction flapAction, turnAction, pauseAction;

    [Header("Player")]
    public int playerIndex = 0; // 0 or 1

    private Rigidbody2D rb;
    private Vector2 vel;
    private float face = 1f;   // +1 right, -1 left
    private bool flapTap;      // consumed once per physics tick
    private float stickX;      // -1 and +1 (Turn axis)
    private bool invincible;

    // CONFIG ACCESS
    // central GameManager for a single source of truth.
    private GameConfig C => GameManager.I != null ? GameManager.I.config : null;

    // --------------------------------------------------------------------------------
    // LIFECYCLE
    // --------------------------------------------------------------------------------
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;


        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // freeze Z rotation up front—player only faces L/R by design.
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    private void OnEnable()
    {
        if (inputActions == null) return;
        var map = inputActions.FindActionMap(actionMapName, false);
        if (map == null) return;

        flapAction  = map.FindAction(flapActionName,  false);
        turnAction  = map.FindAction(turnActionName,  false);
        pauseAction = map.FindAction(pauseActionName, false);
        if (flapAction == null || turnAction == null || pauseAction == null) return;

        // event for the discrete flap (button press) + cached axis value
        // so we get clean tap to flap.
        flapAction.performed += FlapGoBrr;
        turnAction.performed += TurnWiggle;
        turnAction.canceled  += TurnChill;
        pauseAction.performed += PauseTogglePls;

        flapAction.Enable();
        turnAction.Enable();
        pauseAction.Enable();
    }

    private void OnDisable()
    {
        if (flapAction  != null) { flapAction.performed  -= FlapGoBrr;  flapAction.Disable(); }
        if (turnAction  != null) { turnAction.performed  -= TurnWiggle; turnAction.canceled -= TurnChill; turnAction.Disable(); }
        if (pauseAction != null) { pauseAction.performed -= PauseTogglePls; pauseAction.Disable(); }
    }

    // --------------------------------------------------------------------------------
    // INPUT
    // --------------------------------------------------------------------------------
    private void FlapGoBrr(InputAction.CallbackContext ctx) { flapTap = true; }
    private void TurnWiggle(InputAction.CallbackContext ctx) { stickX = ctx.ReadValue<float>(); }
    private void TurnChill (InputAction.CallbackContext ctx) { stickX = 0f; }

    private void PauseTogglePls(InputAction.CallbackContext ctx)
    {
        // route through GameManager so all systems read a single pause state. We could set Time.timeScale here directly (Its better to have GameManager)
        if (GameManager.I == null) return;
        GameManager.I.SetPaused(!GameManager.I.IsPaused);
    }

    // --------------------------------------------------------------------------------
    // GAME LOOP
    // --------------------------------------------------------------------------------
    private void Update()
    {
        if (GameManager.I == null || C == null || GameManager.I.IsPaused) return;

        // instant flip to match the GDD’s “only face L/R”.
        if (stickX < -0.1f) face = -1f;
        else if (stickX > 0.1f) face = 1f;

        var s = transform.localScale;
        s.x = Mathf.Sign(face) * (Mathf.Abs(s.x) > 0 ? Mathf.Abs(s.x) : 1f);
        transform.localScale = s;
    }

    private void FixedUpdate()
    {
        if (GameManager.I == null || C == null) return;

        if (GameManager.I.IsPaused)
        {
            // Unity 6 API: linearVelocity (2D)
            rb.linearVelocity = Vector2.zero;
            return;
        }

        vel = rb.linearVelocity;

        // manual Vector2.down so we can keep gravity “weak” and scene-local.
        vel += Vector2.down * C.gravity * Time.fixedDeltaTime;

        if (flapTap)
        {
            vel += Vector2.up * C.flapImpulse;

            // Horizontal impulse equals vertical when holding L/R
            // impulse to match the spec exactly. We could scale by stick magnitude to be analog-sensitive, but for now we don´t.
            if (Mathf.Abs(stickX) > 0.1f)
                vel += new Vector2(Mathf.Sign(stickX) * C.horizontalImpulse, 0f);
        }


        // exponential approach via Lerp + exp for frame-rate independence
        // and to only damp X while preserving Y control explicitly.
        vel = Vector2.Lerp(vel, new Vector2(0f, vel.y),
            1f - Mathf.Exp(-C.airFriction * Time.fixedDeltaTime));


        // per axis clamp so both horizontal and vertical independently
        // respect the GDD’s 1 tile/s max. We could use clamp by magnitude (Vector2.ClampMagnitude) instead, but this feels better.
        vel.x = Mathf.Clamp(vel.x, -C.maxMoveSpeed, C.maxMoveSpeed);
        vel.y = Mathf.Clamp(vel.y, -C.maxMoveSpeed, C.maxMoveSpeed);

        rb.linearVelocity = vel;
        flapTap = false; // consume tap once per physics tick
    }

    // --------------------------------------------------------------------------------
    // COLLISION
    // --------------------------------------------------------------------------------
    public void Bounce(Vector2 normal, bool stingerVsStinger)
    {
        if (C == null) return;

     
        // Vector2.Reflect for correct response at any normal,
        // then apply a custom damp factor to distinguish stinger vs wall.
        var reflected = Vector2.Reflect(rb.linearVelocity, normal);
        float damp = stingerVsStinger ? C.stingerBounceDampen : C.wallBounceDampen;
        rb.linearVelocity = reflected * damp;
    }

    // --------------------------------------------------------------------------------
    // INVINCIBILITY
    // --------------------------------------------------------------------------------
    public bool IsInvincible => invincible;


    // coroutine for clarity and to keep the state change localized. We could track a float timer in Update instead (but we don´t)
    public void SetInvincible(float time)
    {
        if (gameObject.activeInHierarchy) StartCoroutine(InvFrames(time));
    }

    private System.Collections.IEnumerator InvFrames(float t)
    {
        invincible = true;
        yield return new WaitForSeconds(t);
        invincible = false;
    }
}
