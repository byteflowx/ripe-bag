using System;
using App.Scripts.Domain.Runs;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Components.Game
{
    public sealed class TipDefinition
    {
        private readonly GameActionKind[] _allowed;

        public string Id { get; }
        public Func<string> Text { get; }
        public string IconClass { get; }
        public Func<Run, bool> IsDue { get; }
        public Func<VisualElement> Target { get; }
        public bool IsOptional { get; }
        public float Padding { get; }

        public bool RequiresAction => _allowed.Length > 0;

        public TipDefinition(string id, Func<string> text, string iconClass, Func<Run, bool> isDue, Func<VisualElement> target, GameActionKind[] allowed, bool isOptional, float padding)
        {
            Id = id;
            Text = text;
            IconClass = iconClass;
            IsDue = isDue;
            Target = target;
            _allowed = allowed;
            IsOptional = isOptional;
            Padding = padding;
        }

        public bool Allows(GameActionKind kind) => Array.IndexOf(_allowed, kind) >= 0;
    }
}
