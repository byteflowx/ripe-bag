using App.Scripts.Domain.Collection;
using App.Scripts.Domain.Content;
using App.Scripts.Domain.Items;
using App.Scripts.UI.Constants;
using App.Scripts.UI.Services.UIService;
using App.Scripts.UI.Toolkit.Base;
using App.Scripts.UI.Toolkit.Components.Game;
using UnityEngine.UIElements;

namespace App.Scripts.UI.Toolkit.Popups
{
    public sealed class CollectionPopup : UIPopup
    {
        private const string CARD_CLASS = "collection-item";
        private const string HEADER_CLASS = "collection-item__header";
        private const string NAME_CLASS = "collection-item__name";
        private const string PRICE_CLASS = "collection-item__price";
        private const string COIN_CLASS = "collection-item__coin";
        private const string PRICE_VALUE_CLASS = "collection-item__price-value";
        private const string DESCRIPTION_CLASS = "collection-item__description";
        private const string STAGES_CLASS = "collection-item__stages";
        private const string STAGE_CLASS = "collection-stage";
        private const string UNKNOWN_CLASS = "collection-stage--unknown";
        private const string PICTURE_CLASS = "collection-stage__picture";
        private const string VALUE_CLASS = "collection-stage__value";
        private const string PROGRESS_FORMAT = "{0} / {1}";
        private const string GROWS = "+";
        private const string UNKNOWN = "?";

        private readonly ICollectionService _collection;
        private readonly IGameContentService _content;
        private readonly IUIService _ui;

        private Label _progress;
        private VisualElement _grid;
        private ArmedButton _forget;

        public override bool ShowOverlay => false;

        public CollectionPopup(ICollectionService collection, IGameContentService content, IUIService ui)
        {
            _collection = collection;
            _content = content;
            _ui = ui;
        }

        protected override void SetVisualElements()
        {
            _progress = Root.Q<Label>(UxmlCollectionNames.PROGRESS);
            _grid = Root.Q<VisualElement>(UxmlCollectionNames.GRID);
            _forget = new ArmedButton(Root.Q<VisualElement>(UxmlCollectionNames.FORGET_BUTTON));
        }

        protected override void RegisterCallbacks()
        {
            Root.Q<VisualElement>(UxmlCollectionNames.FORGET_BUTTON).AddManipulator(new Clickable(Forget));
            Root.Q<VisualElement>(UxmlCollectionNames.CLOSE_BUTTON).AddManipulator(new Clickable(_ui.ClosePopup<CollectionPopup>));
        }

        protected override void OnShow()
        {
            _forget.Disarm();
            Render();
        }

        private void Forget()
        {
            if (!_forget.Confirm(false))
                return;

            _collection.ForgetAll();
            Render();
        }

        private void Render()
        {
            _progress.text = string.Format(PROGRESS_FORMAT, _collection.DiscoveredCount, _collection.TotalCount);
            _grid.Clear();

            foreach (ItemDefinition item in _content.Catalog.Items)
                _grid.Add(CreateCard(item));
        }

        private VisualElement CreateCard(ItemDefinition item)
        {
            VisualElement card = GameElementFactory.Element(CARD_CLASS);
            VisualElement header = GameElementFactory.Element(HEADER_CLASS);
            VisualElement price = GameElementFactory.Element(PRICE_CLASS);
            VisualElement stages = GameElementFactory.Element(STAGES_CLASS);

            price.Add(GameElementFactory.Icon(IconClasses.COIN, COIN_CLASS));
            price.Add(GameElementFactory.Text(item.Price.ToString(), PRICE_VALUE_CLASS));
            header.Add(GameElementFactory.Text(item.Title.GetLocalizedString(), NAME_CLASS));
            header.Add(price);
            card.Add(header);
            card.Add(GameElementFactory.Text(item.Description.GetLocalizedString(), DESCRIPTION_CLASS));

            for (int i = 0; i < item.Stages.Count; i++)
            {
                ItemStage stage = item.Stages[i];

                if (stage.LeavesBag)
                    continue;

                bool known = _collection.IsDiscovered(item, i);
                VisualElement cell = GameElementFactory.Element(STAGE_CLASS);
                cell.EnableInClassList(UNKNOWN_CLASS, !known);
                cell.Add(GameElementFactory.Picture(stage.Icon, PICTURE_CLASS));
                cell.Add(GameElementFactory.Text(known ? stage.Value + (stage.ValuePerDay > 0 ? GROWS : string.Empty) : UNKNOWN, VALUE_CLASS));
                stages.Add(cell);
            }

            card.Add(stages);

            return card;
        }
    }
}
