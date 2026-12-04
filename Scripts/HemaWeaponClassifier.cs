using UnityEngine;
using ThunderRoad;

namespace HemaAI
{
    // Maps a held Item onto one of the weapon-style keys used by HemaMoveCurriculum
    // (the same style names as STYLE_ORDER in generate_hema_full.py). id-substring
    // matching is the SDK's own convention for this - see ItemModuleAI.cs's internal
    // fallback ("Axe"/"Mace" -> Swing) - with ItemModuleAI's handling/attack-type
    // fields as a fallback for weapons that don't match a known id pattern.
    public static class HemaWeaponClassifier
    {
        public static string ClassifyItem(Item item)
        {
            // Per-call logging removed - this runs every ~0.5s while any item is held
            // (HemaTrainingHud's weapon-check interval) and was confirmed correct across
            // every style tested; it was drowning out rarer, more useful logs. The actual
            // grab-event log in HemaWeaponTracker still reports the classification result
            // once per grab, which is the moment that actually matters.
            if (item == null || string.IsNullOrEmpty(item.itemId)) return null;
            return ClassifyById(item.itemId);
        }

        private static string ClassifyById(string id)
        {
            // Item has no .data field of its own - itemId is the Catalog lookup key
            // (Item.cs's own GetCustomSnap uses the same Catalog.GetData<ItemData>(itemId) call).
            if (Contains(id, "Buckler")) return "Buckler";
            if (Contains(id, "Shield")) return "Shield";
            // Found via analysis of Medieval MegaPack's catalog (Nexus mod, personal-use
            // analysis, not copied): blunt weapons (mace/war hammer/morning star) had no
            // classification at all before this and fell through to the Longsword default,
            // which is wrong - blunt-weapon HEMA (mordhau grip vs. plate armor) is real,
            // distinct material from edged longsword technique.
            if (Contains(id, "Mace") || Contains(id, "Warhammer") || Contains(id, "WarHammer") || Contains(id, "MorningStar") || Contains(id, "Morningstar")) return "Mace";
            if (Contains(id, "Dagger")) return "Dagger";
            if (Contains(id, "Spear")) return "Spear";
            if (Contains(id, "Staff")) return "Staff";
            if (Contains(id, "Halberd") || Contains(id, "Bardiche") || Contains(id, "Poleaxe")) return "Poleaxe";
            if (Contains(id, "Great") || Contains(id, "Claymore") || Contains(id, "Zweihander")) return "Greatsword";
            if (Contains(id, "Falchion") || Contains(id, "Messer")) return "Messer";
            if (Contains(id, "Saber") || Contains(id, "Sabre") || Contains(id, "Cutlass") || Contains(id, "Viennoise")) return "Saber";
            if (Contains(id, "Rapier")) return "Rapier";
            if (Contains(id, "DuelingSword") || Contains(id, "Smallsword")) return "Smallsword";
            if (Contains(id, "Axe")) return "Axe";
            if (Contains(id, "Long") && Contains(id, "Sword")) return "Longsword";
            if (Contains(id, "Sword")) return "ArmingSword";

            // No id match - fall back to the coarse handling/attack-type axes so an
            // unrecognized weapon still gets a sensible generic drill list.
            ItemData data = Catalog.GetData<ItemData>(id);
            var moduleAI = data?.GetModule<ItemModuleAI>();
            if (moduleAI != null)
            {
                Debug.Log($"[HemaAI][Weapon][Classify] '{id}' had no id match, using ItemModuleAI fallback (handling={moduleAI.weaponHandling}, attackTypes={moduleAI.weaponAttackTypes})");
                if (moduleAI.primaryClass == ItemModuleAI.WeaponClass.Shield) return "Shield";
                if (moduleAI.weaponHandling == ItemModuleAI.WeaponHandling.TwoHanded) return "Greatsword";
                bool canThrust = (moduleAI.weaponAttackTypes & ItemModuleAI.AttackTypeFlags.Thrust) != 0;
                bool canSwing = (moduleAI.weaponAttackTypes & ItemModuleAI.AttackTypeFlags.Swing) != 0;
                if (canThrust && !canSwing) return "Rapier";
            }
            else
            {
                Debug.Log($"[HemaAI][Weapon][Classify] '{id}' had no id match and no ItemModuleAI found - defaulting to Longsword");
            }

            return "Longsword";
        }

        // Merges a main-hand style with an off-hand style into a dual-wield curriculum
        // key (e.g. Rapier + Dagger -> "Rapier_Dagger"), or null if there's no known combo.
        public static string CombineStyles(string a, string b)
        {
            bool Has(string style) => a == style || b == style;

            if (Has("Rapier") && Has("Dagger")) return "Rapier_Dagger";
            if (Has("ArmingSword") && Has("Buckler")) return "ArmingSword_Buckler";
            if (Has("ArmingSword") && Has("Shield")) return "Sword_Shield";
            return null;
        }

        private static bool Contains(string haystack, string needle)
        {
            return haystack.IndexOf(needle, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
