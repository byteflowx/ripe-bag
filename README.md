# Ripe Bag

An item collection and inventory game. Buy items from the shop and keep them in your bag while they age. Sell each one at the right moment, and finish with as many coins as you can in 15 days.

## Run

Use Unity **6000.6.12f1**. Open `Assets/App/Scenes/Boot.unity` and press Play.

## Gameplay

- **Shop (collection):** 3 random offers a day. Each card shows the price and a price forecast.
- **Bag (inventory):** 6 slots. Every buy or sell is an action, and every action passes one day.
- **Aging:** each item goes through stages, and its price changes from stage to stage (a berry ripens and then goes moldy).
- **Fairs:** days 5, 10 and 15 double all prices.
- **Auras:** Ice stops food from aging. The Hourglass makes other items age twice as fast.
- **Progress:** stars at 70 / 110 / 160 coins. A collection book fills with every stage you discover. Ice and the Hourglass unlock after your first finished run.

## Structure

`Assets/App/Scripts` holds one assembly per layer. Each layer depends only on the layers above it in this list.

| Layer | Responsibility |
| --- | --- |
| `Core` | Constants, enums, `Result`, logging |
| `Engine` | Unity services behind interfaces: Addressables, audio, storage, localization, effects |
| `Domain` | Game rules and data (`Run`, items, auras, collection, progress). No UI code. |
| `UI` | UI Toolkit screens, popups and visual feedback. Renders `Domain` state. |
| `Composition` | VContainer root scope and the boot state machine |

Content lives in `Assets/App/Addressables`: ScriptableObjects, string tables, UXML/USS and SVG art.

## Adding an item

1. **Create the asset:** Create → Ripe Bag → Item, saved in `StaticData/Game/Items`.
2. **Set its fields:** id, price and stages (start age, value, icon from `UI/Images/Items`).
3. **Add its text:** add `ITEM_<NAME>_TITLE` and `ITEM_<NAME>_DESC` to the `Items` string table.
4. **Make it available:** add the asset to `StaticData/Game/ItemCatalog`.

A new behavior works the same way. Create → Ripe Bag → Aging Aura makes an aura: choose the tag it affects and its age rate (0 freezes items, 2 doubles their aging speed). Then assign it to an item. No code changes are needed for either.
