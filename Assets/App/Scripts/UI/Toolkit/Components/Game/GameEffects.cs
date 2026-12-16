using System;
using App.Scripts.UI.Constants;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class GameEffects : IDisposable
    {
        private const string GHOST_CLASS = "ghost";
        private const float HALF = 0.5f;
        private const float FULL_PERCENT = 100f;
        private const float HALF_PERCENT = 50f;
        private const float COIN_FLIGHT_SECONDS = 0.62f;
        private const float COIN_STAGGER_SECONDS = 0.055f;
        private const float COINS_PER_FLYING_COIN = 3f;
        private const int MAX_FLYING_COINS = 8;
        private const float COIN_SIZE = 60f;
        private const float TURN_SECONDS = 0.6f;
        private const float TURN_PEAK = 0.6f;
        private const float TURN_START_SCALE = 0.2f;
        private const float TURN_PEAK_SCALE = 1.22f;
        private const float TURN_START_ANGLE = -25f;
        private const float TURN_PEAK_ANGLE = 6f;
        private const float AWAY_SECONDS = 1.4f;
        private const float AWAY_X = 90f;
        private const float AWAY_Y = -520f;
        private const float AWAY_ANGLE = 20f;
        private const float HOP_SECONDS = 0.4f;
        private const float POP_SECONDS = 0.4f;
        private const float POP_SCALE = 1.25f;
        private const float NIGHT_SECONDS = 0.5f;
        private const float NIGHT_PEAK = 0.4f;
        private const float NIGHT_OPACITY = 0.45f;
        private const float PLUS_SECONDS = 1.3f;
        private const float PLUS_SHOWN = 0.18f;
        private const float PLUS_LEAVING = 0.7f;
        private const float PLUS_START_Y = 40f;
        private const float PLUS_END_Y = -24f;
        private const float PLUS_START_SCALE = 0.6f;
        private const float FILL_SECONDS = 0.5f;
        private const float BUBBLE_SECONDS = 0.35f;
        private const float BUBBLE_START_SCALE = 0.7f;
        private const float MOVE_SECONDS = 0.35f;
        private const float PULSE_SECONDS = 1.1f;
        private const float RING_SPREAD = 18f;
        private const float PULSE_SPREAD = 92f;

        private readonly VisualElement _stage;
        private readonly VisualElement _layer;
        private readonly VisualElement _night;
        private readonly VisualElement _dayPlus;
        private float _fillPercent = -FULL_PERCENT;

        public GameEffects(VisualElement stage, VisualElement layer, VisualElement night, VisualElement dayPlus)
        {
            _stage = stage;
            _layer = layer;
            _night = night;
            _dayPlus = dayPlus;
        }

        public Rect BoundsOf(VisualElement element) => _stage.WorldToLocal(element.worldBound);

        public void FlyPicture(VectorImage image, Rect from, Rect to, float seconds)
        {
            Fly(GameElementFactory.Picture(image, GHOST_CLASS), from, to, seconds, 0f);
        }

        public void FlyCoins(Rect from, int amount, Rect to)
        {
            int count = Mathf.Min(MAX_FLYING_COINS, Mathf.CeilToInt(amount / COINS_PER_FLYING_COIN));
            Rect start = new(from.center.x - COIN_SIZE / 2f, from.center.y - COIN_SIZE / 2f, COIN_SIZE, COIN_SIZE);

            for (int i = 0; i < count; i++)
                Fly(GameElementFactory.Icon(IconClasses.COIN, GHOST_CLASS), start, to, COIN_FLIGHT_SECONDS, i * COIN_STAGGER_SECONDS);
        }

        public void Turn(VisualElement element, float delay)
        {
            Animate(element, TURN_SECONDS, t =>
            {
                float scale = t < TURN_PEAK
                    ? Mathf.Lerp(TURN_START_SCALE, TURN_PEAK_SCALE, EaseOut(t / TURN_PEAK))
                    : Mathf.Lerp(TURN_PEAK_SCALE, 1f, EaseOut((t - TURN_PEAK) / (1f - TURN_PEAK)));
                float angle = t < TURN_PEAK
                    ? Mathf.Lerp(TURN_START_ANGLE, TURN_PEAK_ANGLE, EaseOut(t / TURN_PEAK))
                    : Mathf.Lerp(TURN_PEAK_ANGLE, 0f, EaseOut((t - TURN_PEAK) / (1f - TURN_PEAK)));
                element.style.scale = new Scale(new Vector2(scale, scale));
                element.style.rotate = new Rotate(Angle.Degrees(angle));
            }).SetDelay(delay);
        }

        public void Away(VisualElement element)
        {
            Animate(element, AWAY_SECONDS, t =>
            {
                float k = EaseOut(t);
                element.style.translate = new Translate(AWAY_X * k, AWAY_Y * k);
                element.style.rotate = new Rotate(Angle.Degrees(AWAY_ANGLE * k));
                element.style.opacity = 1f - k;
            });
        }

        public void Hop(VisualElement marker)
        {
            Animate(marker, HOP_SECONDS, t => marker.style.translate = new Translate(Length.Percent(FULL_PERCENT * (EaseOut(t) - 1f)), 0f));
        }

        public void Pop(VisualElement element)
        {
            Animate(element, POP_SECONDS, t =>
            {
                float scale = t < HALF ? Mathf.Lerp(1f, POP_SCALE, EaseOut(t / HALF)) : Mathf.Lerp(POP_SCALE, 1f, EaseOut((t - HALF) / HALF));
                element.style.scale = new Scale(new Vector2(scale, scale));
            });
        }

        public void Night()
        {
            _night.style.display = DisplayStyle.Flex;
            Animate(_night, NIGHT_SECONDS, t => _night.style.opacity = t < NIGHT_PEAK
                    ? Mathf.Lerp(0f, NIGHT_OPACITY, EaseOut(t / NIGHT_PEAK))
                    : Mathf.Lerp(NIGHT_OPACITY, 0f, EaseOut((t - NIGHT_PEAK) / (1f - NIGHT_PEAK))))
                .OnComplete(() => _night.style.display = DisplayStyle.None);
        }

        public void DayPlus(float centerX)
        {
            _dayPlus.style.left = centerX;
            _dayPlus.style.display = DisplayStyle.Flex;
            Animate(_dayPlus, PLUS_SECONDS, t =>
            {
                float k = t < PLUS_SHOWN ? EaseOut(t / PLUS_SHOWN) : 1f;
                float leave = t > PLUS_LEAVING ? EaseOut((t - PLUS_LEAVING) / (1f - PLUS_LEAVING)) : 0f;
                float y = Mathf.Lerp(PLUS_START_Y, 0f, k) + PLUS_END_Y * leave;
                float scale = Mathf.Lerp(PLUS_START_SCALE, 1f, k);
                _dayPlus.style.translate = new Translate(Length.Percent(-HALF_PERCENT), y);
                _dayPlus.style.scale = new Scale(new Vector2(scale, scale));
                _dayPlus.style.opacity = k - leave;
            }).OnComplete(() => _dayPlus.style.display = DisplayStyle.None);
        }

        public void Fill(VisualElement fill, float fraction)
        {
            float from = _fillPercent;
            float to = FULL_PERCENT * (Mathf.Min(1f, fraction) - 1f);
            Animate(fill, FILL_SECONDS, t =>
            {
                _fillPercent = Mathf.Lerp(from, to, EaseOut(t));
                fill.style.translate = new Translate(Length.Percent(_fillPercent), 0f);
            });
        }

        public void PopIn(VisualElement element)
        {
            Animate(element, BUBBLE_SECONDS, t =>
            {
                float k = EaseOut(t);
                float scale = Mathf.Lerp(BUBBLE_START_SCALE, 1f, k);
                element.style.scale = new Scale(new Vector2(scale, scale));
                element.style.opacity = k;
            });
        }

        public void Move(VisualElement element, Rect from, Rect to)
        {
            Vector2 offset = from.center - to.center;
            Vector2 size = new(from.width / to.width, from.height / to.height);
            Animate(element, MOVE_SECONDS, t =>
            {
                float k = EaseOut(t);
                Vector2 translate = Vector2.Lerp(offset, Vector2.zero, k);
                element.style.translate = new Translate(translate.x, translate.y);
                element.style.scale = new Scale(Vector2.Lerp(size, Vector2.one, k));
            });
        }

        public void Pulse(VisualElement ring)
        {
            Animate(ring, PULSE_SECONDS, t =>
            {
                float k = EaseOut(t);
                Vector2 hole = ring.parent.layout.size;
                float x = Mathf.Lerp(1f, (hole.x + PULSE_SPREAD) / (hole.x + RING_SPREAD), k);
                float y = Mathf.Lerp(1f, (hole.y + PULSE_SPREAD) / (hole.y + RING_SPREAD), k);
                ring.style.scale = new Scale(new Vector2(x, y));
                ring.style.opacity = 1f - k;
            }).SetLoops(-1);
        }

        public void Stop(VisualElement element)
        {
            DOTween.Kill(element);
        }

        public void Dispose()
        {
            DOTween.Kill(this);
        }

        private void Fly(VisualElement ghost, Rect from, Rect to, float seconds, float delay)
        {
            ghost.pickingMode = PickingMode.Ignore;
            ghost.style.width = from.width;
            ghost.style.height = from.height;
            _layer.Add(ghost);

            float endScale = to.width / from.width;

            Animate(ghost, seconds, t =>
            {
                float k = EaseInOut(t);
                Vector2 position = Vector2.Lerp(from.position, to.position, k);
                float scale = Mathf.Lerp(1f, endScale, k);
                ghost.style.translate = new Translate(position.x, position.y);
                ghost.style.scale = new Scale(new Vector2(scale, scale));
            }).SetDelay(delay).OnComplete(ghost.RemoveFromHierarchy);
        }

        private Tween Animate(VisualElement element, float seconds, Action<float> apply)
        {
            DOTween.Kill(element);
            apply(0f);

            float progress = 0f;

            return DOTween.To(() => progress, value =>
                {
                    progress = value;
                    apply(value);
                }, 1f, seconds)
                .SetEase(Ease.Linear)
                .SetTarget(element)
                .SetId(this);
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t);

        private static float EaseInOut(float t) => (1f - Mathf.Cos(Mathf.PI * t)) / 2f;
    }
}
