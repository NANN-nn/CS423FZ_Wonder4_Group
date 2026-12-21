using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.XR;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Input;

/// <summary>Connects OpenXR tracking and input to the existing first-person scene.</summary>
[DefaultExecutionOrder(-200)]
public sealed class StationVr : MonoBehaviour
{
    private static StationVr active;
    private playerController player;
    private Camera eye;
    private Transform origin;
    private Transform hand;
    private Transform aim;
    private Transform holdPoint;
    private PlayerInteractor interactor;
    private StationVrPanels panels;
    private LineRenderer beam;
    private LineRenderer reticle;
    private Material beamMaterial;
    private readonly Vector3[] reticleDirections = new Vector3[24];
    private readonly Vector3[] reticlePoints = new Vector3[24];

    private InputAction headPosition, headRotation, headTracked;
    private InputAction handPosition, handRotation, aimPosition, aimRotation, handTracked;
    private InputAction move, turn, grip, trigger, drop, back, recenter, haptic;
    private readonly List<InputAction> actions = new List<InputAction>();
    private bool turnReady = true;
    private bool calibrated;
    private bool simulated;
    private Vector3 neutralHead;
    private bool readyToAim;
    private Vector3 floorOffset;
    private MonitorViewManager seat;
    private Vector3 seatTrackingCenter;
    private MonitorCameraController cctv;
    private MonitorScreenClick monitorScreens;
    private float nextFeedRefresh;

    public static bool Active => active != null;
    public static bool InputFocused => Active
        ? active.simulated || OpenXRUtility.IsSessionFocused : Application.isFocused;
    private static bool AimReady => Active && InputFocused && active.readyToAim;
    public static bool InteractPressed => AimReady && active.grip.WasPressedThisFrame();
    public static bool DropPressed => AimReady && active.drop.WasPressedThisFrame();
    public static bool BackPressed => Active && InputFocused && active.back.WasPressedThisFrame();
    public static bool UsePressed => AimReady && active.trigger.WasPressedThisFrame();
    public static bool UseReleased => Active && active.trigger.WasReleasedThisFrame();
    public static bool UseHeld => AimReady && active.trigger.IsPressed();
    public static bool AimAvailable => !Active || AimReady;
    public static bool PlayerLocked => Active && !active.interactor.InputEnabled;
    public static bool PointerOverUi => Active && active.panels != null && active.panels.PointerOverUi;
    public static Vector2 Move => Active && InputFocused ? active.move.ReadValue<Vector2>() : Vector2.zero;
    public static Transform HoldPoint => Active ? active.holdPoint : null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register() => SceneManager.sceneLoaded += Bootstrap;

    private static void Bootstrap(Scene scene, LoadSceneMode mode)
    {
        if (active != null) return;
        playerController actor = FindAnyObjectByType<playerController>();
        if (actor != null)
            actor.StartCoroutine(EnableWhenRequested(actor));
    }

    private static IEnumerator EnableWhenRequested(playerController actor)
    {
        string[] args = Environment.GetCommandLineArgs();
        bool preview = Application.isEditor && Array.IndexOf(args, "-station-vr-preview") >= 0;
        bool quest = Application.platform == RuntimePlatform.Android;
        bool requested = quest || Array.IndexOf(args, "-station-vr") >= 0;
        if (!requested && !preview) yield break;
        // XR Plug-in Management starts the Android loader before loading the scene.
        if (!preview && !quest)
        {
            XRManagerSettings manager = XRGeneralSettings.Instance?.Manager;
            if (manager == null)
            {
                Debug.LogError("[Station VR] No XR settings were found for this build.");
                yield break;
            }
            if (!manager.isInitializationComplete)
            {
                yield return manager.InitializeLoader();
                if (manager.activeLoader == null)
                {
                    Debug.LogError("[Station VR] OpenXR could not load. Start the headset's Link session and check the active OpenXR runtime.");
                    yield break;
                }
                manager.StartSubsystems();
            }
        }

        float until = Time.realtimeSinceStartup + 10f;
        while (actor != null && !preview && !XRSettings.isDeviceActive
            && Time.realtimeSinceStartup < until)
            yield return null;
        if (actor == null) yield break;
        if (!preview && !XRSettings.isDeviceActive)
        {
            Debug.LogError("[Station VR] OpenXR did not start. Check the active runtime and loader.");
            yield break;
        }
        if (!preview && !quest) Application.runInBackground = true;
        Install(actor, preview);
    }

    public static StationVr Install(playerController actor, bool preview = false)
    {
        if (active != null) return active;
        var target = actor.GetComponentInChildren<PlayerInteractor>(true);
        if (target == null || target.InteractionCamera == null)
            throw new InvalidOperationException("Station VR requires the main scene player and interaction camera.");
        var rig = actor.gameObject.AddComponent<StationVr>();
        rig.Initialize(actor, target, preview);
        return rig;
    }

    private void Initialize(playerController actor, PlayerInteractor target, bool preview)
    {
        player = actor;
        interactor = target;
        eye = target.InteractionCamera;
        simulated = preview;
        active = this;
        var brain = eye.GetComponent<CinemachineBrain>();
        if (brain != null) brain.enabled = false;
        eye.stereoTargetEye = StereoTargetEyeMask.Both;
        eye.nearClipPlane = 0.045f;
        eye.GetUniversalAdditionalCameraData().allowXRRendering = true;
        var body = player.GetComponent<CharacterController>();
        floorOffset = Vector3.up * (body.center.y - body.height * .5f);
        origin = new GameObject("Station XR Tracking Origin").transform;
        origin.SetParent(transform, false);
        hand = new GameObject("Station Right Controller").transform;
        hand.SetParent(origin, false);
        aim = new GameObject("Station Controller Aim").transform;
        aim.SetParent(origin, false);
        holdPoint = new GameObject("Station Tool Grip").transform;
        holdPoint.SetParent(hand, false);
        holdPoint.localPosition = new Vector3(0f, -.035f, .12f);
        holdPoint.localRotation = Quaternion.identity;

        const string right = "<XRController>{RightHand}/";
        const string left = "<XRController>{LeftHand}/";
        headPosition = Bind("<XRHMD>/centerEyePosition");
        headRotation = Bind("<XRHMD>/centerEyeRotation");
        headTracked = Bind("<XRHMD>/isTracked", true);
        handPosition = Bind(right + "devicePosition");
        handRotation = Bind(right + "deviceRotation");
        aimPosition = Bind(right + "pointerPosition");
        aimRotation = Bind(right + "pointerRotation");
        handTracked = Bind(right + "isTracked", true);
        move = Bind(left + "primary2DAxis");
        turn = Bind(right + "primary2DAxis");
        grip = Bind(right + "gripPressed", true);
        drop = Bind(right + "secondaryButton", true);
        trigger = Bind(right + "triggerPressed", true);
        back = Bind(left + "secondaryButton", true);
        recenter = Bind(left + "thumbstickClicked", true);
        haptic = Bind(right + "haptic");
        if (preview)
        {
            move.Disable(); move.AddBinding("<Gamepad>/leftStick"); move.Enable();
            turn.Disable(); turn.AddBinding("<Gamepad>/rightStick"); turn.Enable();
            grip.Disable(); grip.AddBinding("<Gamepad>/leftShoulder"); grip.Enable();
            trigger.Disable(); trigger.AddBinding("<Gamepad>/rightTrigger"); trigger.Enable();
            back.Disable(); back.AddBinding("<Gamepad>/buttonNorth"); back.Enable();
            drop.Disable(); drop.AddBinding("<Gamepad>/buttonEast"); drop.Enable();
        }

        foreach (Camera camera in FindObjectsByType<Camera>(FindObjectsInactive.Include))
            if (camera != eye && camera.targetTexture != null)
            {
                camera.stereoTargetEye = StereoTargetEyeMask.None;
                camera.GetUniversalAdditionalCameraData().allowXRRendering = false;
            }
        cctv = FindAnyObjectByType<MonitorCameraController>();
        monitorScreens = cctv != null ? cctv.GetComponent<MonitorScreenClick>() : null;
        if (cctv != null)
            for (int i = 0; i < 3; i++)
            {
                Camera feed = cctv.GetCamera(i);
                if (feed != null) feed.enabled = false;
            }
        var line = new GameObject("Station Controller Beam");
        line.transform.SetParent(transform, false);
        beam = line.AddComponent<LineRenderer>();
        beam.positionCount = 2;
        beam.startWidth = .0035f;
        beam.endWidth = .0015f;
        beam.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        beam.receiveShadows = false;
        Shader beamShader = Shader.Find("Sprites/Default");
        if (beamShader != null) beam.sharedMaterial = beamMaterial = new Material(beamShader);
        var cursor = new GameObject("Station Controller Reticle");
        cursor.transform.SetParent(transform, false);
        reticle = cursor.AddComponent<LineRenderer>();
        reticle.enabled = false;
        reticle.useWorldSpace = false;
        reticle.loop = true;
        reticle.alignment = LineAlignment.TransformZ;
        reticle.positionCount = reticlePoints.Length;
        reticle.startColor = reticle.endColor = new Color(.68f, .96f, .96f, 1f);
        reticle.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        reticle.receiveShadows = false;
        reticle.sortingOrder = short.MaxValue;
        if (beamMaterial != null) reticle.sharedMaterial = beamMaterial;
        for (int i = 0; i < reticleDirections.Length; i++)
        {
            float angle = 2f * Mathf.PI * i / reticleDirections.Length;
            reticleDirections[i] = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
        }
        panels = new StationVrPanels(eye);
        SampleTracking();
        Application.onBeforeRender += SampleTracking;
    }

    private InputAction Bind(string path, bool button = false)
    {
        var action = new InputAction(type: button ? InputActionType.Button : InputActionType.Value,
            binding: path);
        action.Enable();
        actions.Add(action);
        return action;
    }

    private void Update()
    {
        if (player == null || eye == null) return;
        bool focused = InputFocused;
        if (focused && recenter.WasPressedThisFrame()) calibrated = false;
        SampleTracking();
        float axis = focused ? turn.ReadValue<Vector2>().x : 0f;
        if (Mathf.Abs(axis) < .35f) turnReady = true;
        if (turnReady && player.InputEnabled && Time.timeScale > 0f && Mathf.Abs(axis) > .72f)
        {
            turnReady = false;
            Vector3 before = eye.transform.position;
            player.transform.Rotate(Vector3.up, Mathf.Sign(axis) * 30f, Space.World);
            SampleTracking();
            // Keep the user's physical head position fixed while rotating the scene.
            origin.position += Vector3.ProjectOnPlane(before - eye.transform.position, Vector3.up);
            SampleTracking();
        }
        Ray ray = ControllerRay;
        panels.Update(ray, focused && readyToAim, UsePressed, UseHeld, UseReleased);
        bool focus = interactor.InputEnabled && interactor.FeedbackTarget != null;
        beam.enabled = focused && readyToAim && (panels.PointerOverUi || focus || seat != null);
        reticle.enabled = false;
        if (beam.enabled)
        {
            float length = panels.PointerOverUi ? panels.Distance : 2f;
            bool validTarget = panels.PointerOverControl;
            bool screenTarget = !panels.PointerOverUi && seat != null && monitorScreens != null
                && monitorScreens.TryGetPointedScreen(ray, out _, out length);
            if (screenTarget)
            {
                validTarget = true;
            }
            else if (!panels.PointerOverUi)
            {
                length = 2f;
                if (Physics.Raycast(ray, out RaycastHit hit, length, ~0, QueryTriggerInteraction.Ignore))
                {
                    length = hit.distance;
                    validTarget = focus;
                }
            }
            if (!simulated && haptic.controls.Count > 0
                && (UsePressed && (panels.PointerOverControl || screenTarget) || InteractPressed && focus))
                OpenXRInput.SendHapticImpulse(haptic, .22f, .055f);

            Color tint = validTarget
                ? new Color(.28f, .78f, .78f, .82f) : new Color(.36f, .50f, .51f, .48f);
            beam.startColor = tint;
            tint.a *= .65f;
            beam.endColor = tint;
            beam.SetPosition(0, ray.origin);
            Vector3 endpoint = ray.GetPoint(length);
            beam.SetPosition(1, endpoint);
            if (validTarget)
            {
                // Face the eye and sit just in front of the hit surface. Scale
                // with eye distance so the target stays small and legible.
                Vector3 toEye = eye.transform.position - endpoint;
                reticle.transform.SetPositionAndRotation(endpoint + toEye.normalized * .004f,
                    Quaternion.LookRotation(-toEye, eye.transform.up));
                bool pressing = UseHeld && (panels.PointerOverControl || screenTarget) || grip.IsPressed() && focus;
                float radius = Mathf.Clamp(toEye.magnitude * (pressing ? .008f : .01f), .003f, .025f);
                for (int i = 0; i < reticlePoints.Length; i++)
                    reticlePoints[i] = reticleDirections[i] * radius;
                reticle.SetPositions(reticlePoints);
                reticle.widthMultiplier = radius * .36f;
                reticle.startColor = reticle.endColor = pressing ? Color.white : new Color(.68f, .96f, .96f, 1f);
                reticle.enabled = true;
            }
        }
    }

    private void LateUpdate()
    {
        if (cctv == null || !ShiftStartMenu.ShiftStarted || ShiftAudioDirector.EndingActive
            || Time.unscaledTime < nextFeedRefresh) return;
        // Stagger the original monitor feeds across frames. These are flat
        // surveillance images, while the headset view updates every frame.
        nextFeedRefresh = Time.unscaledTime + .033f;
        Camera feed = cctv.GetCamera(feedIndex);
        if (feed != null) feed.Render();
        feedIndex = (feedIndex + 1) % 3;
    }

    private int feedIndex;

    private void SampleTracking()
    {
        if (eye == null || origin == null) return;
        bool trackedHead = simulated || headTracked.IsPressed();
        if (!trackedHead)
        {
            readyToAim = false;
            return;
        }
        Vector3 raw = simulated ? Vector3.zero : headPosition.ReadValue<Vector3>();
        Quaternion rotation = simulated ? Quaternion.identity : headRotation.ReadValue<Quaternion>();
        if (!calibrated)
        {
            neutralHead = raw;
            seatTrackingCenter = raw;
            calibrated = true;
        }
        MonitorViewManager nextSeat = MonitorViewManager.ActiveSession;
        if (nextSeat != seat)
        {
            seat = nextSeat;
            seatTrackingCenter = raw;
        }
        Vector3 center = seat != null ? seatTrackingCenter : neutralHead;
        Vector3 localEye = raw - center;
        if (seat != null && seat.OverviewPose != null)
        {
            Transform pose = seat.OverviewPose;
            Quaternion yaw = Quaternion.Euler(0f, pose.eulerAngles.y, 0f);
            eye.transform.SetPositionAndRotation(pose.position + yaw * localEye, yaw * rotation);
            SetHandPose(pose.position, yaw, raw, center);
        }
        else
        {
            Vector3 standing = origin.position + floorOffset + Vector3.up * 1.66f;
            Quaternion yaw = player.transform.rotation;
            eye.transform.SetPositionAndRotation(standing + yaw * localEye, yaw * rotation);
            SetHandPose(standing, yaw, raw, center);
        }
    }

    private void SetHandPose(Vector3 anchor, Quaternion yaw, Vector3 rawHead, Vector3 center)
    {
        readyToAim = simulated || handTracked.IsPressed();
        if (!readyToAim) return;
        Vector3 p = simulated ? rawHead + new Vector3(.22f, -.16f, .22f)
            : handPosition.ReadValue<Vector3>();
        Quaternion q = simulated ? Quaternion.identity : handRotation.ReadValue<Quaternion>();
        hand.SetPositionAndRotation(anchor + yaw * (p - center), yaw * q);
        bool hasAimPose = !simulated && aimPosition.controls.Count > 0 && aimRotation.controls.Count > 0;
        aim.SetPositionAndRotation(hasAimPose
            ? anchor + yaw * (aimPosition.ReadValue<Vector3>() - center) : hand.position,
            hasAimPose ? yaw * aimRotation.ReadValue<Quaternion>() : hand.rotation);
    }

    private Ray ControllerRay => new Ray(aim.position, aim.forward);

    public static Ray AimRay(Camera fallback) => AimReady ? active.ControllerRay
        : fallback.ViewportPointToRay(new Vector3(.5f, .5f));

    public static Vector3 AimViewport(Camera fallback, Vector3 point)
    {
        if (!AimReady) return fallback.WorldToViewportPoint(point);
        Vector3 local = active.aim.InverseTransformPoint(point);
        float depth = Mathf.Max(local.z, .01f);
        return new Vector3(.5f + local.x / depth * .55f,
            .5f + local.y / depth * .55f, local.z);
    }

    public static Vector3 MovementForward(Transform fallback)
        => Active && active.eye != null ? active.eye.transform.forward : fallback.forward;

    public static void PlaceWorldMarker(Canvas canvas, RectTransform label, Vector3 position)
    {
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = active.eye;
        RectTransform rect = (RectTransform)canvas.transform;
        rect.sizeDelta = new Vector2(170f, 86f);
        rect.SetPositionAndRotation(position, Quaternion.LookRotation(
            position - active.eye.transform.position, Vector3.up));
        float scale = rect.parent != null ? rect.parent.lossyScale.x : 1f;
        rect.localScale = Vector3.one * (.0014f / Mathf.Max(.001f, scale));
        label.anchoredPosition = Vector2.zero;
    }

    private void OnDestroy()
    {
        if (active != this) return;
        active = null;
        Application.onBeforeRender -= SampleTracking;
        foreach (InputAction action in actions) action.Dispose();
        panels?.Dispose();
        if (beamMaterial != null) Destroy(beamMaterial);
    }
}
