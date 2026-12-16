using System;
using System.Threading;
using App.Scripts.UI.Toolkit.Manipulators;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Base
{
    public abstract class UIView : IDisposable
    {
        protected VisualElement Root { get; private set; }
        protected EventRegistry Events { get; private set; }

        protected abstract string VisibleClass { get; }
        protected abstract string HiddenClass { get; }

        protected virtual string ClosingClass => null;
        protected virtual string AnimationClass => null;

        private bool IsAnimated => ClosingClass != null;

        protected CancellationToken LifetimeToken => _lifetime.Token;

        private readonly CancellationTokenSource _lifetime = new();
        private int _transitionGeneration;

        public void Initialize(VisualElement root)
        {
            Root = root;
            Events = new EventRegistry();

            SetVisualElements();
            RegisterCallbacks();

            foreach (ScrollView scroll in Root.Query<ScrollView>().ToList())
                scroll.AddManipulator(new DragScrollManipulator());

            if (AnimationClass != null)
                Root.AddToClassList(AnimationClass);

            OnInitialized();

            HideImmediately();
        }

        protected virtual void OnInitialized() { }

        protected abstract void SetVisualElements();
        protected abstract void RegisterCallbacks();

        public virtual void Show()
        {
            int generation = ++_transitionGeneration;

            Root.style.display = DisplayStyle.Flex;
            Root.RemoveFromClassList(HiddenClass);

            if (IsAnimated)
            {
                Root.RemoveFromClassList(ClosingClass);
                Root.RemoveFromClassList(VisibleClass);
                ViewTransition.AfterStateResolved(Root, () => Open(generation));
            }
            else
            {
                Root.AddToClassList(VisibleClass);
            }

            OnShow();
        }

        public virtual void Hide()
        {
            OnHide();

            int generation = ++_transitionGeneration;

            Root.RemoveFromClassList(VisibleClass);

            if (IsAnimated)
            {
                Root.AddToClassList(ClosingClass);
                ViewTransition.AfterTransition(Root, () => Close(generation));
                return;
            }

            Root.AddToClassList(HiddenClass);
            Root.style.display = DisplayStyle.None;
        }

        public virtual void HideImmediately()
        {
            OnHide();

            _transitionGeneration++;

            Root.style.display = DisplayStyle.None;
            Root.RemoveFromClassList(VisibleClass);
            Root.RemoveFromClassList(HiddenClass);

            if (!IsAnimated)
                return;

            Root.RemoveFromClassList(ClosingClass);
        }

        private void Open(int generation)
        {
            if (generation != _transitionGeneration)
                return;

            Root.AddToClassList(VisibleClass);
        }

        private void Close(int generation)
        {
            if (generation != _transitionGeneration)
                return;

            Root.RemoveFromClassList(ClosingClass);
            Root.AddToClassList(HiddenClass);
            Root.style.display = DisplayStyle.None;
        }

        protected virtual void OnShow() { }
        protected virtual void OnHide() { }

        public virtual void Dispose()
        {
            _transitionGeneration++;
            _lifetime.Cancel();
            _lifetime.Dispose();
            Events?.Dispose();
        }
    }
}
