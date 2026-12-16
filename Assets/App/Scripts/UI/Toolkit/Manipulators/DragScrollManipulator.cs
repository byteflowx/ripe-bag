using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Manipulators
{
    public sealed class DragScrollManipulator : PointerManipulator
    {
        private const float DRAG_THRESHOLD = 8f;

        private ScrollView _scrollView;
        private Vector2 _startPosition;
        private Vector2 _startOffset;
        private int _pointerId = PointerId.invalidPointerId;
        private bool _dragging;

        protected override void RegisterCallbacksOnTarget()
        {
            _scrollView = target as ScrollView;

            if (_scrollView == null)
                throw new InvalidOperationException($"{nameof(DragScrollManipulator)} must target a {nameof(ScrollView)}");

            target.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.button != 0 || evt.pointerId != PointerId.mousePointerId)
                return;

            if (evt.target is VisualElement element && element.GetFirstAncestorOfType<Scroller>() != null)
                return;

            _pointerId = evt.pointerId;
            _startPosition = evt.position;
            _startOffset = _scrollView.scrollOffset;
            _dragging = false;
        }

        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (evt.pointerId != _pointerId)
                return;

            if (evt.pressedButtons == 0)
            {
                if (target.HasPointerCapture(_pointerId))
                    target.ReleasePointer(_pointerId);

                Reset();
                return;
            }

            Vector2 delta = (Vector2)evt.position - _startPosition;

            if (!_dragging)
            {
                if (delta.magnitude < DRAG_THRESHOLD)
                    return;

                _dragging = true;
                target.CapturePointer(_pointerId);
            }

            _scrollView.scrollOffset = Clamp(_startOffset - delta);
            evt.StopPropagation();
        }

        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointerId)
                return;

            bool wasDragging = _dragging;

            Reset();

            if (!wasDragging)
                return;

            target.ReleasePointer(evt.pointerId);
            evt.StopPropagation();
        }

        private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            if (_dragging)
                Reset();
        }

        private Vector2 Clamp(Vector2 offset)
        {
            bool horizontal = _scrollView.mode != ScrollViewMode.Vertical;
            bool vertical = _scrollView.mode != ScrollViewMode.Horizontal;

            return new Vector2(
                horizontal ? Mathf.Clamp(offset.x, 0f, Mathf.Max(0f, _scrollView.horizontalScroller.highValue)) : _startOffset.x,
                vertical ? Mathf.Clamp(offset.y, 0f, Mathf.Max(0f, _scrollView.verticalScroller.highValue)) : _startOffset.y);
        }

        private void Reset()
        {
            _pointerId = PointerId.invalidPointerId;
            _dragging = false;
        }
    }
}
