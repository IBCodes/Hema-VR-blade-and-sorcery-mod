using System.Collections.Generic;
using UnityEngine;
using ThunderRoad;

namespace HemaAI
{
    // Tracks which Item is currently in each of the player's hands.
    // There's no confirmed "item spawned" event to hook (EventManager.cs only declares
    // onCreatureSpawn, verified against the real assembly), so this polls Item.allActive
    // the same way HemaAIMod polls Creature.all for enemies, and hooks each new item's
    // Handle grab/ungrab events (Interactable.OnTouchActionEvent, confirmed in
    // Interactable.cs) exactly once instead of polling every frame for the held item itself.
    public class HemaWeaponTracker
    {
        private readonly HashSet<Item> _seenItems = new HashSet<Item>();
        private Item _rightItem;
        private Item _leftItem;
        private bool _firstUpdateLogged;

        public void Update()
        {
            int activeCount = 0;
            int newCount = 0;
            foreach (Item item in Item.allActive)
            {
                activeCount++;
                if (item == null || _seenItems.Contains(item)) continue;
                newCount++;
                _seenItems.Add(item);
                HookHandles(item);
            }

            if (!_firstUpdateLogged)
            {
                _firstUpdateLogged = true;
                Debug.Log($"[HemaAI][Weapon][CHECKPOINT] Update() first call - Item.allActive count={activeCount}, newly hooked={newCount}");
            }
        }

        public string GetHeldStyle()
        {
            Item mainItem = _rightItem ?? _leftItem;
            if (mainItem == null) return null;

            Item other = ReferenceEquals(mainItem, _rightItem) ? _leftItem : _rightItem;
            Item offItem = (other != null && other != mainItem) ? other : null;

            string mainStyle = HemaWeaponClassifier.ClassifyItem(mainItem);
            if (offItem != null)
            {
                string combo = HemaWeaponClassifier.CombineStyles(mainStyle, HemaWeaponClassifier.ClassifyItem(offItem));
                if (combo != null) return combo;
            }
            return mainStyle;
        }

        private void HookHandles(Item item)
        {
            // Per-item "hooked" logging removed - confirmed working every session (handles
            // are always found), and it was drowning out the more useful OnHandleAction log
            // below under ~26 environment-prop hook lines every time a new area loads.
            foreach (Handle handle in item.GetComponentsInChildren<Handle>())
            {
                Handle capturedHandle = handle;
                handle.OnTouchActionEvent += (RagdollHand hand, Interactable.Action action) => OnHandleAction(item, capturedHandle, hand, action);
            }
        }

        private void OnHandleAction(Item item, Handle handle, RagdollHand hand, Interactable.Action action)
        {
            // Kept unconditional (fires for enemies too, not just the player) - this is the
            // diagnostic for the two-handed Longsword/Greatsword grip question: it shows
            // exactly which handle (including "Handle2" if the model has one) any creature
            // grabs, so a real device log can confirm whether an enemy AI ever grabs a
            // second handle on these weapons at all.
            bool isPlayer = hand?.creature != null && hand.creature.isPlayer;
            Debug.Log($"[HemaAI][Weapon][CHECKPOINT] OnHandleAction: item='{item.itemId}' handle='{handle?.name}' action={action} handSide={hand?.side} creature='{(hand?.creature != null ? (hand.creature.data?.name ?? hand.creature.name) : "NULL")}' isPlayer={isPlayer}");

            if (!isPlayer) return;

            if (action == Interactable.Action.Grab)
            {
                if (hand.side == Side.Right) _rightItem = item;
                else if (hand.side == Side.Left) _leftItem = item;
                Debug.Log($"[HemaAI][Weapon][CHECKPOINT] Player grabbed '{item.itemId}' in {hand.side} hand -> classified as '{HemaWeaponClassifier.ClassifyItem(item)}'");
            }
            else if (action == Interactable.Action.Ungrab)
            {
                if (hand.side == Side.Right && _rightItem == item) _rightItem = null;
                else if (hand.side == Side.Left && _leftItem == item) _leftItem = null;
            }
        }
    }
}
