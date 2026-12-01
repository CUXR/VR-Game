using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>Delayed assistance for an authored climb route. Never changes its layout.</summary>
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(AlternatingClimbFlow))]
public sealed class ClimbHintAssist : MonoBehaviour
{
    public Transform routeStart;
    public Transform routeTop;
    public Wire completionWire;
    public bool findNearbyWire;
    [Min(.1f)] public float enterDistance = 2.5f;
    [Min(.1f)] public float exitDistance = 3.3f;
    [Min(0)] public float waitSeconds = 8f;
    [Min(.01f)] public float progressHeight = .15f;
    [Min(.1f)] public float topRadius = .85f;
    [Min(0)] public float topHeightTolerance = .25f;
    [Min(.1f)] public float topHoldSeconds = 2f;
    [Min(0)] public float finishDelay = 3f;
    [Min(.01f)] public float fadeSeconds = .7f;

    readonly ClimbHintState state = new ClimbHintState();
    AlternatingClimbFlow flow;
    CartClimbTutorialZone zone;
    XROrigin rig;
    Renderer[] visuals;
    bool[] originallyHidden;
    TMP_Text[] labels;
    float[] labelAlpha;
    Holdable holdable;
    XRGrabInteractable grab;
    bool nearby, collected, heightInitialized;
    float weight, progressY;

    void Awake()
    {
        flow = GetComponent<AlternatingClimbFlow>();
        zone = GetComponent<CartClimbTutorialZone>();
        visuals = GetComponentsInChildren<Renderer>(true);
        originallyHidden = new bool[visuals.Length];
        for (int i = 0; i < visuals.Length; i++) originallyHidden[i] = visuals[i].forceRenderingOff;
        labels = GetComponentsInChildren<TMP_Text>(true);
        labelAlpha = new float[labels.Length];
        for (int i = 0; i < labels.Length; i++) labelAlpha[i] = labels[i].alpha;
    }

    void OnEnable()
    {
        ApplyVisibility(0);
        if (grab) grab.selectEntered.AddListener(OnGrabbed);
    }

    void OnGrabbed(SelectEnterEventArgs args) { collected = true; }

    void Start()
    {
        // Bind once to the wire at this route's destination, never to a wire the player carries past it.
        if (!completionWire && findNearbyWire && routeTop)
        {
            float best = 1.5f * 1.5f;
            foreach (var wire in FindObjectsByType<Wire>(FindObjectsSortMode.None))
            {
                float distance = (wire.transform.position - routeTop.position).sqrMagnitude;
                if (distance < best) { best = distance; completionWire = wire; }
            }
            if (!completionWire) Debug.LogWarning("Climb hint: no wire near destination; top arrival still completes this hint.", this);
        }
        if (completionWire)
        {
            holdable = completionWire.GetComponent<Holdable>();
            grab = completionWire.GetComponent<XRGrabInteractable>();
            if (grab) grab.selectEntered.AddListener(OnGrabbed);
        }
    }

    void LateUpdate()
    {
        var camera = Camera.main;
        if (!rig && camera) rig = camera.GetComponentInParent<XROrigin>();
        if (!rig || !camera || !routeStart || !routeTop)
        {
            ApplyVisibility(0);
            return;
        }
        float dt = Time.deltaTime;
        Vector3 feet = rig.Origin.transform.position;
        // Track physical room-scale movement horizontally, but never use eye height as climb progress.
        feet.x = camera.transform.position.x;
        feet.z = camera.transform.position.z;
        float distance = Vector2.Distance(new Vector2(feet.x, feet.z), new Vector2(routeStart.position.x, routeStart.position.z));
        bool allowed = !zone || !zone.isActiveAndEnabled || zone.IsInZone;
        bool wasNearby = nearby;
        nearby = allowed && distance <= (nearby ? Mathf.Max(enterDistance, exitDistance) : enterDistance)
            && feet.y >= routeStart.position.y - 1f && feet.y <= routeTop.position.y + 1f;
        if (!heightInitialized || !wasNearby || !nearby) { progressY = feet.y; heightInitialized = true; }
        bool progressing = feet.y >= progressY + progressHeight;
        if (progressing || feet.y < progressY - progressHeight) progressY = feet.y;
        float topDistance = Vector2.Distance(new Vector2(feet.x, feet.z), new Vector2(routeTop.position.x, routeTop.position.z));
        bool atTop = nearby && topDistance <= topRadius && feet.y >= routeTop.position.y - topHeightTolerance;
        collected |= (holdable && holdable.IsHeld) || (grab && grab.isSelected);
        state.Step(dt, nearby, progressing, atTop, collected, waitSeconds, topHoldSeconds, finishDelay);
        weight = Mathf.MoveTowards(weight, state.Visible && nearby ? 1f : 0f, dt / Mathf.Max(.01f, fadeSeconds));
        ApplyVisibility(weight);
    }

    void ApplyVisibility(float value)
    {
        flow.visibilityWeight = value;
        for (int i = 0; i < visuals.Length; i++)
            if (visuals[i]) visuals[i].forceRenderingOff = originallyHidden[i] || value <= 0;
        for (int i = 0; i < labels.Length; i++) if (labels[i]) labels[i].alpha = labelAlpha[i] * value;
    }

    void OnDisable()
    {
        if (grab) grab.selectEntered.RemoveListener(OnGrabbed);
        weight = 0;
        flow.visibilityWeight = 1;
        for (int i = 0; i < visuals.Length; i++) if (visuals[i]) visuals[i].forceRenderingOff = originallyHidden[i];
        for (int i = 0; i < labels.Length; i++) if (labels[i]) labels[i].alpha = labelAlpha[i];
    }
}
