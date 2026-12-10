using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Places the production canvases in space and sends tracked-pointer events to their controls.</summary>
internal sealed class StationVrPanels
{
    private sealed class Panel
    {
        public Canvas Canvas;
        public RectTransform Rect;
        public GraphicRaycaster Raycaster;
        public float Width;
        public float Offset;
        public bool WasVisible;
        public bool Follow;
        public bool Modal;
    }

    private readonly Camera eye;
    private readonly List<Panel> panels = new List<Panel>();
    private readonly HashSet<Canvas> discovered = new HashSet<Canvas>();
    private float scanAfter;
    private PointerEventData pointer;
    private GameObject hover;
    private GameObject pressed;
    private GameObject drag;
    private RaycastResult pressHit;
    public bool PointerOverUi { get; private set; }
    public bool PointerOverControl { get; private set; }
    public float Distance { get; private set; }

    public StationVrPanels(Camera eyeCamera) => eye = eyeCamera;

    public void Update(Ray ray, bool tracked, bool down, bool held, bool up)
    {
        if (Time.unscaledTime >= scanAfter)
        {
            scanAfter = Time.unscaledTime + .25f;
            CollectCanvases();
        }
        foreach (Panel panel in panels)
        {
            if (panel.Canvas == null) continue;
            bool visible = panel.Canvas.isActiveAndEnabled;
            if (visible && (panel.Follow || !panel.WasVisible || panel.Modal && ModalChanged))
                Place(panel);
            panel.WasVisible = visible;
        }
        priorModal = IsModal;

        EventSystem events = EventSystem.current;
        if (events == null) return;
        if (pointer == null || currentEvents != events)
        {
            pointer = new PointerEventData(events) { pointerId = -201, button = PointerEventData.InputButton.Left };
            currentEvents = events;
        }
        RaycastResult best = default;
        Vector2 screen = default;
        float nearest = 4f;
        int highest = int.MinValue;
        if (tracked)
            foreach (Panel panel in panels)
            {
                if (panel.Raycaster == null || !panel.Raycaster.isActiveAndEnabled
                    || !panel.Canvas.isActiveAndEnabled) continue;
                if (panel.Canvas.sortingOrder < highest) continue;
                Plane plane = new Plane(panel.Rect.forward, panel.Rect.position);
                if (!plane.Raycast(ray, out float d) || d > 4f) continue;
                if (panel.Canvas.sortingOrder == highest && d >= nearest) continue;
                Vector3 hit = ray.GetPoint(d);
                Vector2 projected = eye.WorldToScreenPoint(hit);
                Graphic graphic = HitGraphic(panel, hit, projected);
                if (graphic == null) continue;
                best = new RaycastResult
                {
                    gameObject = graphic.gameObject,
                    module = panel.Raycaster,
                    depth = graphic.depth,
                    distance = d,
                    sortingOrder = panel.Canvas.sortingOrder,
                    worldPosition = hit,
                    worldNormal = -panel.Rect.forward,
                    screenPosition = projected
                };
                nearest = d;
                highest = panel.Canvas.sortingOrder;
                screen = projected;
            }
        PointerOverUi = best.gameObject != null;
        Selectable control = PointerOverUi ? best.gameObject.GetComponentInParent<Selectable>() : null;
        PointerOverControl = control != null && control.isActiveAndEnabled && control.IsInteractable();
        Distance = nearest;
        pointer.delta = screen - lastScreen;
        pointer.position = screen;
        lastScreen = screen;
        pointer.pointerCurrentRaycast = best;
        SetHover(ExecuteEvents.GetEventHandler<IPointerEnterHandler>(best.gameObject));
        if (down && PointerOverUi)
        {
            pressHit = best;
            pointer.pointerPressRaycast = best;
            pointer.pressPosition = screen;
            pointer.eligibleForClick = true;
            pressed = ExecuteEvents.ExecuteHierarchy(best.gameObject, pointer, ExecuteEvents.pointerDownHandler);
            if (pressed == null) pressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(best.gameObject);
            pointer.pointerPress = pressed;
            drag = ExecuteEvents.GetEventHandler<IDragHandler>(best.gameObject);
            pointer.pointerDrag = drag;
            if (drag != null)
            {
                ExecuteEvents.Execute(drag, pointer, ExecuteEvents.initializePotentialDrag);
                ExecuteEvents.Execute(drag, pointer, ExecuteEvents.beginDragHandler);
            }
        }
        if (held && drag != null && PointerOverUi)
            ExecuteEvents.Execute(drag, pointer, ExecuteEvents.dragHandler);
        if ((up || !held) && (pressed != null || drag != null)) Release(best, up && tracked);

        // Retain the press raycast when the user moves off a held control, so
        // release still reaches the pressure button that received pointer-down.
        if (pressed != null) pointer.pointerPressRaycast = pressHit;
    }

    private Graphic HitGraphic(Panel panel, Vector3 hit, Vector2 projected)
    {
        // The controller can point beyond the desktop mirror's viewport. Test
        // the world-space geometry, then honor the usual UI raycast filters.
        Graphic top = null;
        IList<Graphic> graphics = GraphicRegistry.GetGraphicsForCanvas(panel.Canvas);
        for (int i = 0; i < graphics.Count; i++)
        {
            Graphic graphic = graphics[i];
            if (!graphic.isActiveAndEnabled || !graphic.raycastTarget || graphic.canvasRenderer.cull
                || graphic.depth < 0 || top != null && graphic.depth <= top.depth) continue;
            Vector2 local = graphic.rectTransform.InverseTransformPoint(hit);
            Rect rect = graphic.rectTransform.rect;
            Vector4 padding = graphic.raycastPadding;
            if (local.x < rect.xMin + padding.x || local.x > rect.xMax - padding.z
                || local.y < rect.yMin + padding.y || local.y > rect.yMax - padding.w) continue;
            if (graphic.Raycast(projected, eye)) top = graphic;
        }
        return top;
    }

    private EventSystem currentEvents;
    private Vector2 lastScreen;
    private int priorModal;
    private int IsModal => ShiftAudioDirector.EndingActive ? 5
        : !ShiftStartMenu.ShiftStarted ? 4
        : Time.timeScale <= 0f ? 3
        : MonitorViewManager.ActiveSession != null ? 2
        : StationVr.PlayerLocked ? 1 : 0;
    private bool ModalChanged => IsModal != priorModal;

    private void Release(RaycastResult best, bool click)
    {
        if (pressed != null)
        {
            ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerUpHandler);
            if (click && pressed == ExecuteEvents.GetEventHandler<IPointerClickHandler>(best.gameObject))
                ExecuteEvents.Execute(pressed, pointer, ExecuteEvents.pointerClickHandler);
        }
        if (drag != null) ExecuteEvents.Execute(drag, pointer, ExecuteEvents.endDragHandler);
        pointer.pointerPress = null;
        pointer.pointerDrag = null;
        pointer.eligibleForClick = false;
        pressed = drag = null;
    }

    private void SetHover(GameObject target)
    {
        if (hover == target) return;
        if (hover != null) ExecuteEvents.Execute(hover, pointer, ExecuteEvents.pointerExitHandler);
        hover = target;
        pointer.pointerEnter = target;
        if (hover != null) ExecuteEvents.Execute(hover, pointer, ExecuteEvents.pointerEnterHandler);
    }

    private void CollectCanvases()
    {
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
        {
            if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay
                || !discovered.Add(canvas)) continue;
            if (canvas.name == "Required Handbook Direction" || canvas.name == "Disposal Direction")
                continue;
            bool hud = canvas.name == "Objective HUD" || canvas.name == "Context Controls";
            if (canvas.name == "Interaction Hint" || canvas.name == "Anomaly Arrival Interference"
                || canvas.name == "Robot Reward Transition" || canvas.name == "Corridor Screen Errors (Runtime)")
            {
                canvas.gameObject.SetActive(false);
                continue;
            }
            // Scale the production layout as one physical panel. Keeping its
            // 1920x1080 reference size preserves authored hit targets and fonts.
            var size = new Vector2(1920f, 1080f);
            var scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler != null && scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                size = scaler.referenceResolution;
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = eye;
            if (scaler != null) scaler.dynamicPixelsPerUnit = 1.5f;
            RectTransform rect = (RectTransform)canvas.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(.5f, .5f);
            rect.sizeDelta = size;

            bool cctv = canvas.name == "CCTV Camera Navigation";
            var panel = new Panel
            {
                Canvas = canvas,
                Rect = rect,
                Raycaster = canvas.GetComponent<GraphicRaycaster>(),
                Width = hud ? 1.65f : cctv ? 1.6f : 1.72f,
                Offset = cctv ? -.23f : 0f,
                Follow = hud,
                Modal = !hud
            };
            panels.Add(panel);
            Place(panel);
        }
    }

    private void Place(Panel panel)
    {
        Vector3 forward = Vector3.ProjectOnPlane(eye.transform.forward, Vector3.up);
        if (forward.sqrMagnitude < .01f) forward = Vector3.forward;
        forward.Normalize();
        float distance = panel.Follow ? 1.65f : 1.28f;
        // Sorting order also moves closer layers forward so stereo depth and
        // ray selection agree when pause opens above a repair puzzle.
        if (!panel.Follow) distance -= Mathf.Clamp(panel.Canvas.sortingOrder, 0, 4500) * .000035f;
        float nominal = distance;
        if (Physics.Raycast(eye.transform.position, forward, out RaycastHit wall,
            distance, ~0, QueryTriggerInteraction.Ignore))
            distance = Mathf.Max(.32f, wall.distance - .065f);
        panel.Rect.SetPositionAndRotation(eye.transform.position + forward * distance
            + Vector3.up * (panel.Offset - .10f), Quaternion.LookRotation(forward, Vector3.up));
        float parentScale = panel.Rect.parent != null ? panel.Rect.parent.lossyScale.x : 1f;
        panel.Rect.localScale = Vector3.one * (panel.Width * (distance / nominal)
            / panel.Rect.rect.width / Mathf.Max(.0001f, parentScale));
    }

    public void Dispose()
    {
        if (pointer == null) return;
        Release(default, false);
        SetHover(null);
    }
}
