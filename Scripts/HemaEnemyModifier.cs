using ThunderRoad;
using UnityEngine;

namespace HemaAI
{
    public static class HemaEnemyModifier
    {
        public static bool Apply(Creature creature, HemaRatingProfile p)
        {
            if (creature == null || creature.isPlayer)
            {
                Debug.Log($"[HemaAI][Enemy] Apply skipped - creature null={creature == null}, isPlayer={creature?.isPlayer}");
                return false;
            }
            if (creature.data == null)
            {
                Debug.Log($"[HemaAI][Enemy] Apply skipped - creature.data is null for '{creature.name}'");
                return false;
            }

            string brainId = creature.data.brainId;
            if (string.IsNullOrEmpty(brainId))
            {
                Debug.Log($"[HemaAI][Enemy] Apply skipped - empty brainId for '{creature.data.name ?? creature.name}'");
                return false;
            }

            BrainData brainData = Catalog.GetData<BrainData>(brainId);
            if (brainData == null)
            {
                Debug.LogWarning($"[HemaAI][Enemy] No BrainData for brainId '{brainId}'");
                return false;
            }

            Debug.Log($"[HemaAI][Enemy] Applying rating profile to '{creature.data.name ?? creature.name}' (brainId='{brainId}')");
            ApplyAllModules(brainData, p);

            // Catalog.GetData<BrainData> always returns the same shared cached object per
            // brainId (confirmed in Catalog.cs) -- but the real compiled BrainData also has
            // pooling machinery (TakeFromPool/Instantiate/pooledBrainDataInstances, seen via
            // dnfile, trimmed out of this shipped stub) specifically so each spawned creature
            // gets its OWN runtime copy instead of sharing the catalog template. If this
            // creature's brain.instance is a pooled clone taken before this method ran, tuning
            // only the shared object above would never reach the creature actually fighting.
            // Belt-and-braces: also tune the live instance directly when it's a different object.
            BrainData liveInstance = creature.brain != null ? creature.brain.instance : null;
            if (liveInstance != null && !ReferenceEquals(liveInstance, brainData))
            {
                Debug.Log("[HemaAI][Enemy] creature.brain.instance is a separate pooled copy of the catalog BrainData -- applying profile to the live instance too.");
                ApplyAllModules(liveInstance, p);
            }

            return true;
        }

        private static void ApplyAllModules(BrainData brainData, HemaRatingProfile p)
        {
            brainData.difficulty = p.brainDifficulty;

            ApplyMelee(brainData, p);
            ApplyDefense(brainData, p);
            ApplyDetection(brainData, p);
            ApplyHitReaction(brainData, p);
            ApplyMove(brainData, p);
            ApplyStance(brainData, p);
            ApplyGrapple(brainData, p);
            ApplyAbilities(brainData, p);
        }

        private static void ApplyMelee(BrainData brainData, HemaRatingProfile p)
        {
            var melee = brainData.GetModule<BrainModuleMelee>(false);
            if (melee == null) return;

            // Attack timing
            melee.minMaxTimeBetweenAttack = new Vector2(p.attackCooldownMin, p.attackCooldownMax);
            melee.minAttackBehindChance = p.attackBehindChance;

            // Attack quality - fixes "wide swooping attacks"
            melee.attackMaxAngle = p.attackMaxAngle;
            melee.attackTurnSpeedMultiplier = p.attackTurnSpeedMult;
            melee.animationSpeedMultiplier = p.attackAnimSpeed;
            melee.maxRangeDelta = p.attackRangePrecision;
            melee.weaponReachRatio = p.weaponReachRatio;
            melee.minimumWeaponMassMultiplier = p.minimumWeaponMassMult;

            // Attack commitment - how much damage to interrupt a swing
            melee.minimumDamageToCancelAttack = p.damageToCancel;

            // Riposte
            melee.recoilNothingRiposteChance = new Vector2(p.recoilChance, p.riposteChance);
            melee.minMaxRiposteDelay = new Vector2(p.riposteDelayMin, p.riposteDelayMax);
            melee.riposteSpeedAdditiveModifier = p.riposteSpeedModifier;
            melee.recoilNothingRiposteModifier = new Vector2(p.riposteFatigueRecoil, p.riposteFatigueRiposte);

            // Physics-cull threshold - below this incoming weapon speed, a block collision
            // may be culled/ignored rather than registered as a real block (previously left
            // at the base-game default regardless of rating).
            melee.physicCullBlockMinimum = p.physicCullBlockMinimum;

            // Distance
            melee.meleeSafeDistance = p.meleeSafeDistance;

            // Group combat regulation
            melee.meleeMax = p.meleeMax;

            // Defense composure - fixes "panicked flailing after hit"
            melee.damagedIgnoreDefenseWindow = p.damagedIgnoreDefenseWindow;
        }

        private static void ApplyDefense(BrainData brainData, HemaRatingProfile p)
        {
            var defense = brainData.GetModule<BrainModuleDefense>(false);
            if (defense == null) return;

            // Feint resistance
            defense.aboutToBeHitTiming = p.parryReactionWindow;
            defense.riposteBlockRequirement = p.riposteBlockRequirement;

            // Guard adaptation speed
            defense.parryAdjustSpeed = p.parryAdjustSpeed;

            // Danger awareness
            defense.dangerLevelDecreaseTime = p.dangerDecreaseTime;

            // Shield riposte
            defense.shieldRiposteChance = p.shieldRiposteChance;

            // Dodge control - HEMA fencers parry, they don't duck
            defense.dodgeEnabled = p.dodgeEnabled;

            // Lateral step - HEMA Absetzen (stepping offline)
            defense.sideDodgeEnabled = p.sideDodgeEnabled;

            // Guard commitment - lower = more committed facing, won't spin away
            defense.turnSpeedRatio = p.defenseTurnSpeedRatio;

            // Ringen - fight back while grabbed, don't go limp
            defense.dodgeWhenGrabbed = p.dodgeWhenGrabbed;
            defense.dodgeWhenWeaponGrabbed = p.dodgeWhenWeaponGrabbed;

            // Parry detection geometry - previously left at base-game defaults regardless
            // of rating. A real committed HEMA cut (fast, often two-handed, wider arc than
            // the base game's one-handed-weapon assumption) can fall outside these zones,
            // so the AI never recognizes it as parry-able at all, independent of how good
            // its reaction-time/riposte tuning above is.
            defense.parryDetectionRadius = p.parryDetectionRadius;
            defense.parryHorizontalMaxAngle = p.parryHorizontalMaxAngle;
            defense.parryCircleRadius = p.parryCircleRadius;
            defense.parryCircleHeight = p.parryCircleHeight;

            // Defense radius gating + IK style - found via analysis of Palpatine's "Expert"
            // reference brain (personal-use analysis, not copied verbatim). The base game gates
            // one-hand/shield defense to a narrow radius band regardless of rating; widening it
            // lets a skilled fighter defend across the whole practical range.
            defense.heldDefenseMinRadius = p.heldDefenseMinRadius;
            defense.heldDefenseMaxRadius = p.heldDefenseMaxRadius;
            defense.longDefenseMinRadius = p.longDefenseMinRadius;
            defense.longDefenseMaxRadius = p.longDefenseMaxRadius;
            defense.oneHandUsesIK = p.oneHandUsesIK;
        }

        private static void ApplyDetection(BrainData brainData, HemaRatingProfile p)
        {
            var detection = brainData.GetModule<BrainModuleDetection>(false);
            if (detection == null) return;

            detection.minMaxTouchReactDelay = new Vector2(p.reactionDelayMin, p.reactionDelayMax);
        }

        private static void ApplyHitReaction(BrainData brainData, HemaRatingProfile p)
        {
            var hitReaction = brainData.GetModule<BrainModuleHitReaction>(false);
            if (hitReaction == null) return;

            hitReaction.recoverySpeed = p.recoverySpeed;
            hitReaction.parryRecoilCooldown = p.parryRecoilCooldown;
        }

        private static void ApplyMove(BrainData brainData, HemaRatingProfile p)
        {
            var move = brainData.GetModule<BrainModuleMove>(false);
            if (move == null) return;

            move.runDistance = p.preferredEngageDistance;
            move.tooCloseDistance = p.tooCloseDistance;
            move.strafeMinDelay = p.strafeDelayMin;
            move.strafeMaxDelay = p.strafeDelayMax;

            // Footwork quality - enable custom speed multipliers
            move.locomotionOverride = true;
            move.locomotionBackwardSpeedMultiplier = p.backwardSpeedMult;
            move.locomotionStrafeSpeedMultiplier = p.strafeSpeedMult;
        }

        private static void ApplyStance(BrainData brainData, HemaRatingProfile p)
        {
            var stance = brainData.GetModule<BrainModuleStance>(false);
            if (stance == null) return;

            stance.minMaxTimeBetweenChangeSubStance = new Vector2(
                p.stanceHoldTimeMin, p.stanceHoldTimeMax);

            // StanceDefenseSettings.minMaxIncomingAttackSpeed lives on the MeleeStanceData asset
            // itself (shared per weapon style), not on a per-creature BrainModule, so it has to be
            // reached through the creature's currently-assigned stance rather than through this
            // module directly. currentStanceData may still be null at the point HandleNewCreature
            // calls this (stance assignment can happen after brain init) -- best-effort, confirmed
            // via the LogBrainDiagnostics stance line whether this actually took effect.
            if (stance.currentStanceData is MeleeStanceData meleeStance)
            {
                var settings = meleeStance.defenseSettings;
                settings.minMaxIncomingAttackSpeed = new Vector2(p.incomingAttackSpeedMin, p.incomingAttackSpeedMax);
                meleeStance.defenseSettings = settings;
            }
        }

        private static void ApplyAbilities(BrainData brainData, HemaRatingProfile p)
        {
            // Rock throwing - disable for clean melee training (no picking up rocks mid-fight)
            var throwModule = brainData.GetModule<BrainModuleThrow>(false);
            if (throwModule != null)
                throwModule.rockThrowEnabled = p.rockThrowEnabled;

            // Spell casting - minMana 999 = effectively disabled (enemies never have that much)
            var cast = brainData.GetModule<BrainModuleCast>(false);
            if (cast != null)
                cast.minMana = p.castMinMana;
        }

        private static void ApplyGrapple(BrainData brainData, HemaRatingProfile p)
        {
            // Ringen (HEMA grappling) - skilled fighters escape grabs faster
            var grabbed = brainData.GetModule<BrainModuleGrabbed>(false);
            if (grabbed != null)
            {
                grabbed.freeOneHandDelay = p.grappleEscapeOneHand;
                grabbed.freeBothHandDelay = p.grappleEscapeBothHands;
                grabbed.grabThrowMinVelocity = p.grappleThrowResistance;
            }

            // Weapon retention - skilled fighters maintain grip
            var equipment = brainData.GetModule<BrainModuleEquipment>(false);
            if (equipment != null)
            {
                equipment.allowArmGrabDisarm = p.canBeDisarmedByGrab;
                equipment.grabDisarmPushLevel = p.disarmForceRequired;
            }

            // Fear/morale - skilled fighters don't cower
            var fear = brainData.GetModule<BrainModuleFear>(false);
            if (fear != null)
            {
                fear.receiving = p.canBeFrightened;
                fear.cowerDuration = p.cowerDuration;
            }
        }

        // Runtime override helpers (used by Tier 2 features)

        public static void SetAttackCooldown(BrainData brainData, float min, float max)
        {
            var melee = brainData.GetModule<BrainModuleMelee>(false);
            if (melee == null) return;
            melee.minMaxTimeBetweenAttack = new Vector2(min, max);
        }

        public static void SetAttackBehindChance(BrainData brainData, float chance)
        {
            var melee = brainData.GetModule<BrainModuleMelee>(false);
            if (melee == null) return;
            melee.minAttackBehindChance = chance;
        }
    }
}
