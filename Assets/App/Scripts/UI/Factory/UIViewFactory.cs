using System;
using App.Scripts.UI.Toolkit.Base;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Factory
{
    public sealed class UIViewFactory : IUIViewFactory
    {
        private readonly Func<Type, UIView> _create;

        public UIViewFactory(Func<Type, UIView> create)
        {
            _create = create;
        }

        public TView Create<TView>(VisualElement root) where TView : UIView
        {
            TView view = (TView)_create(typeof(TView));
            view.Initialize(root);
            return view;
        }
    }
}
