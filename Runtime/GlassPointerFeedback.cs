using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Balu.LiquidGlass
{
    [DisallowMultipleComponent]
    public sealed class GlassPointerFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private GlassGraphic glass;
        [SerializeField, Range(0f, 1f)] private float hoverBoost = .12f;
        [SerializeField, Range(0f, 1f)] private float pressedBoost = .22f;
        [SerializeField, Min(.01f)] private float response = 12f;
        private readonly HashSet<int> hovering = new HashSet<int>();
        private readonly HashSet<int> pressing = new HashSet<int>();
        private Selectable selectable;
        private bool selected;
        private float appliedBoost;
        private float baseline;
        private float lastWritten;

        private void OnEnable()
        {
            if (!glass) glass = GetComponentInChildren<GlassGraphic>();
            selectable = GetComponent<Selectable>();
            if (glass) baseline = lastWritten = glass.Intensity;
            appliedBoost = 0;
        }

        private void Update()
        {
            if (!glass) return;
            if (!Mathf.Approximately(glass.Intensity, lastWritten)) baseline = glass.Intensity;
            bool allowed = !selectable || selectable.IsInteractable();
            float desired = !allowed ? 0 : pressing.Count > 0 ? pressedBoost :
                hovering.Count > 0 || selected ? hoverBoost : 0;
            appliedBoost = Mathf.Lerp(appliedBoost, desired, 1 - Mathf.Exp(-response * Time.unscaledDeltaTime));
            if (Mathf.Abs(appliedBoost - desired) < .001f) appliedBoost = desired;
            float next = Mathf.Clamp01(baseline + appliedBoost);
            if (!Mathf.Approximately(glass.Intensity, next)) glass.Intensity = next;
            lastWritten = next;
        }

        private void OnDisable()
        {
            hovering.Clear(); pressing.Clear(); selected = false;
            if (glass && Mathf.Approximately(glass.Intensity, lastWritten)) glass.Intensity = baseline;
            appliedBoost = 0;
        }

        public void OnPointerEnter(PointerEventData e) => hovering.Add(e.pointerId);
        public void OnPointerExit(PointerEventData e) { hovering.Remove(e.pointerId); pressing.Remove(e.pointerId); }
        public void OnPointerDown(PointerEventData e) { if (e.button == PointerEventData.InputButton.Left) pressing.Add(e.pointerId); }
        public void OnPointerUp(PointerEventData e) => pressing.Remove(e.pointerId);
        public void OnSelect(BaseEventData e) => selected = true;
        public void OnDeselect(BaseEventData e) => selected = false;
    }
}
