using UnityEngine;

namespace HemaAI
{
    public static class HemaRatingMapper
    {
        private static readonly HemaRatingProfile Beginner = new HemaRatingProfile
        {
            rating                      = 0f,
            // Attack timing - slow, hesitant
            attackCooldownMin           = 3.5f,
            attackCooldownMax           = 6.0f,
            attackBehindChance          = 0.0f,
            // Attack quality - wide, sweeping, telegraphed
            attackMaxAngle              = 55f,
            attackTurnSpeedMult         = 1.3f,
            attackAnimSpeed             = 0.90f,
            attackRangePrecision        = 0.45f,
            weaponReachRatio            = 0.60f,    // doesn't use full weapon length
            minimumWeaponMassMult       = 0.55f,    // heavy weapons slow them way down
            // Attack commitment - flinches from anything
            damageToCancel              = 3f,       // very easy to interrupt their attacks
            // Riposte - almost never, slow when it happens
            riposteChance               = 0.05f,
            recoilChance                = 0.60f,
            riposteDelayMin             = 2.5f,
            riposteDelayMax             = 4.0f,
            riposteSpeedModifier        = -0.15f,
            shieldRiposteChance         = 0.1f,
            riposteFatigueRecoil        = 0.15f,    // riposte ability degrades fast with consecutive attempts
            riposteFatigueRiposte       = -0.10f,
            // Defense - panicked, flinchy, ducks randomly
            damagedIgnoreDefenseWindow  = 1.0f,
            dodgeEnabled                = true,
            sideDodgeEnabled            = false,    // no lateral step - just ducks
            parryReactionWindow         = 0.85f,
            riposteBlockRequirement     = 0.90f,
            parryAdjustSpeed            = 3.0f,
            dangerDecreaseTime          = 0.3f,
            defenseTurnSpeedRatio       = 1.2f,     // spins around wildly while defending
            // Parry detection - narrow, tentative, misses fast committed cuts
            parryDetectionRadius        = 3.5f,
            parryHorizontalMaxAngle     = 40f,
            parryCircleRadius           = 0.45f,
            parryCircleHeight           = 0.25f,
            physicCullBlockMinimum      = 0.2f,     // fast/subtle strikes often don't register as a block
            // Defense range/IK - base-game defaults, narrow radius, standard IK blocking
            heldDefenseMinRadius        = 0.5f,
            heldDefenseMaxRadius        = 2.0f,
            longDefenseMinRadius        = 1.0f,
            longDefenseMaxRadius        = 5.0f,
            oneHandUsesIK               = true,
            incomingAttackSpeedMin      = 1.0f,     // narrow band - misses very fast committed swings
            incomingAttackSpeedMax      = 4.0f,
            // Feints - a beginner doesn't bait you, they just swing
            feintChance                 = 0.0f,
            feintCooldown               = 999f,
            // Retaliate - a beginner just eats the hit and recovers passively
            retaliateChance             = 0.0f,
            // Distance - poor measure control
            meleeSafeDistance            = 4.5f,
            preferredEngageDistance      = 4.0f,
            tooCloseDistance             = 0.4f,
            // Footwork - poor, static, stumbles backward
            strafeDelayMin              = 3.0f,
            strafeDelayMax              = 8.0f,
            stanceHoldTimeMin           = 2.0f,
            stanceHoldTimeMax           = 5.0f,
            backwardSpeedMult           = 0.5f,     // stumbles backward
            strafeSpeedMult             = 0.6f,     // barely sidesteps
            // Group combat - everyone attacks at once (no discipline)
            meleeMax                    = 4,
            // Reaction
            reactionDelayMin            = 0.3f,
            reactionDelayMax            = 0.8f,
            recoverySpeed               = 0.6f,
            parryRecoilCooldown         = 0.8f,
            // Grapple - easily grabbed and thrown
            grappleEscapeOneHand        = 3.0f,     // slow escape
            grappleEscapeBothHands      = 7.0f,
            grappleThrowResistance      = 1.5f,     // easy to throw
            dodgeWhenGrabbed            = false,    // freezes up when grabbed
            dodgeWhenWeaponGrabbed      = false,
            // Fear - panics easily
            canBeFrightened             = true,
            cowerDuration               = 12.0f,    // cowers for a long time
            // Weapon retention - easily disarmed
            canBeDisarmedByGrab         = true,
            disarmForceRequired         = 1,        // very easy to disarm
            // Abilities - always off, controlled by ModOption at runtime
            rockThrowEnabled            = false,
            castMinMana                 = 999f,
            // Attack variety
            brainDifficulty             = 3,
        };

        private static readonly HemaRatingProfile ClubFighter = new HemaRatingProfile
        {
            rating                      = 1200f,
            // Attack timing - deliberate, measured
            attackCooldownMin           = 1.2f,
            attackCooldownMax           = 2.5f,
            attackBehindChance          = 0.08f,
            // Attack quality - committed cuts, good form
            attackMaxAngle              = 35f,
            attackTurnSpeedMult         = 0.8f,
            attackAnimSpeed             = 1.02f,
            attackRangePrecision        = 0.22f,
            weaponReachRatio            = 0.78f,    // decent reach control
            minimumWeaponMassMult       = 0.70f,    // handles weapon weight properly
            // Attack commitment - won't flinch from light hits
            damageToCancel              = 8f,       // takes a solid hit to stop their attack
            // Riposte - regular, competent
            riposteChance               = 0.50f,
            recoilChance                = 0.20f,
            riposteDelayMin             = 0.8f,
            riposteDelayMax             = 1.5f,
            riposteSpeedModifier        = -0.02f,
            shieldRiposteChance         = 0.35f,
            riposteFatigueRecoil        = 0.05f,    // can maintain riposte exchanges reasonably
            riposteFatigueRiposte       = -0.03f,
            // Defense - composed, parries deliberately
            damagedIgnoreDefenseWindow  = 0.45f,
            dodgeEnabled                = true,
            sideDodgeEnabled            = true,     // can step offline (HEMA Absetzen)
            parryReactionWindow         = 0.50f,
            riposteBlockRequirement     = 0.50f,
            parryAdjustSpeed            = 6.0f,
            dangerDecreaseTime          = 0.6f,
            defenseTurnSpeedRatio       = 0.9f,     // committed facing while defending
            // Parry detection - matches base-game defaults, reliable
            parryDetectionRadius        = 5.0f,
            parryHorizontalMaxAngle     = 60f,
            parryCircleRadius           = 0.6f,
            parryCircleHeight           = 0.35f,
            physicCullBlockMinimum      = 0.1f,
            // Defense range/IK - matches base-game defaults still
            heldDefenseMinRadius        = 0.5f,
            heldDefenseMaxRadius        = 2.0f,
            longDefenseMinRadius        = 1.0f,
            longDefenseMaxRadius        = 5.0f,
            oneHandUsesIK               = true,
            incomingAttackSpeedMin      = 1.5f,
            incomingAttackSpeedMax      = 5.0f,
            // Feints - occasional, matching AdaptiveAI's own default rate
            feintChance                 = 0.08f,
            feintCooldown               = 5.0f,
            // Retaliate - occasional counter through the pain
            retaliateChance             = 0.15f,
            // Distance - proper measure
            meleeSafeDistance            = 3.5f,
            preferredEngageDistance      = 2.8f,
            tooCloseDistance             = 0.65f,
            // Footwork - controlled
            strafeDelayMin              = 1.0f,
            strafeDelayMax              = 4.0f,
            stanceHoldTimeMin           = 5.0f,
            stanceHoldTimeMax           = 12.0f,
            backwardSpeedMult           = 0.8f,     // controlled retreat
            strafeSpeedMult             = 0.9f,     // good lateral movement
            // Group combat - disciplined, take turns
            meleeMax                    = 2,
            // Reaction
            reactionDelayMin            = 0.05f,
            reactionDelayMax            = 0.15f,
            recoverySpeed               = 1.0f,
            parryRecoilCooldown         = 1.5f,
            // Grapple - competent Ringen
            grappleEscapeOneHand        = 1.5f,
            grappleEscapeBothHands      = 4.0f,
            grappleThrowResistance      = 2.5f,
            dodgeWhenGrabbed            = true,     // struggles and dodges while grabbed
            dodgeWhenWeaponGrabbed      = true,
            // Fear - holds composure
            canBeFrightened             = true,     // can still be shaken
            cowerDuration               = 5.0f,
            // Weapon retention - decent grip
            canBeDisarmedByGrab         = true,
            disarmForceRequired         = 2,
            // Abilities
            rockThrowEnabled            = false,
            castMinMana                 = 999f,
            // Attack variety
            brainDifficulty             = 3,
        };

        private static readonly HemaRatingProfile WorldClass = new HemaRatingProfile
        {
            rating                      = 2200f,
            // Attack timing - precise, patient, lethal
            attackCooldownMin           = 0.3f,
            attackCooldownMax           = 1.0f,
            attackBehindChance          = 0.50f,
            // Attack quality - committed, precise, no wasted motion
            attackMaxAngle              = 20f,
            attackTurnSpeedMult         = 0.5f,
            attackAnimSpeed             = 1.12f,
            attackRangePrecision        = 0.08f,
            weaponReachRatio            = 0.92f,    // uses nearly full weapon length
            minimumWeaponMassMult       = 0.85f,    // barely slowed by heavy weapons
            // Attack commitment - commits fully, won't flinch
            damageToCancel              = 15f,      // only a very hard hit stops their attack
            // Riposte - near-guaranteed, instant
            riposteChance               = 0.90f,
            recoilChance                = 0.02f,
            riposteDelayMin             = 0.15f,
            riposteDelayMax             = 0.40f,
            riposteSpeedModifier        = 0.05f,
            shieldRiposteChance         = 0.70f,
            riposteFatigueRecoil        = 0.01f,    // can riposte repeatedly without degradation
            riposteFatigueRiposte       = -0.01f,
            // Defense - stone-cold composure, parries only, steps offline
            damagedIgnoreDefenseWindow  = 0.15f,
            dodgeEnabled                = false,
            sideDodgeEnabled            = true,     // uses lateral step (Absetzen) instead of dodge
            parryReactionWindow         = 0.28f,
            riposteBlockRequirement     = 0.22f,
            parryAdjustSpeed            = 10.0f,
            dangerDecreaseTime          = 1.0f,
            defenseTurnSpeedRatio       = 0.7f,     // very committed facing - doesn't turn away from opponent
            // Parry detection - sees it coming early, wide situational awareness, catches
            // even subtle/fast strikes cleanly
            parryDetectionRadius        = 6.5f,
            parryHorizontalMaxAngle     = 85f,
            parryCircleRadius           = 0.75f,
            parryCircleHeight           = 0.45f,
            physicCullBlockMinimum      = 0.05f,
            // Defense range/IK - widened toward Palpatine's Expert reference (0.1/10.0): defends
            // across almost the whole practical range instead of being radius-gated. oneHandUsesIK
            // off is an experiment matching that same reference brain's choice - verify on device.
            heldDefenseMinRadius        = 0.1f,
            heldDefenseMaxRadius        = 10.0f,
            longDefenseMinRadius        = 0.1f,
            longDefenseMaxRadius        = 10.0f,
            oneHandUsesIK               = false,
            incomingAttackSpeedMin      = 2.5f,     // reference value from Two Handed Enemies Remaster analysis
            incomingAttackSpeedMax      = 6.0f,
            // Feints - a world-class fencer baits you deliberately, matching AdaptiveAI's
            // own top rate (0.15) with a shorter cooldown so it can happen more than once a fight
            feintChance                 = 0.15f,
            feintCooldown               = 3.0f,
            // Retaliate - a world-class fencer fights back through pain, not just recovers
            retaliateChance             = 0.35f,
            // Distance - precise measure, controls engagement
            meleeSafeDistance            = 3.0f,
            preferredEngageDistance      = 2.2f,
            tooCloseDistance             = 0.85f,
            // Footwork - constant, fluid, precise
            strafeDelayMin              = 0.0f,
            strafeDelayMax              = 1.5f,
            stanceHoldTimeMin           = 8.0f,
            stanceHoldTimeMax           = 20.0f,
            backwardSpeedMult           = 1.0f,     // full-speed controlled retreat
            strafeSpeedMult             = 1.0f,     // full-speed lateral movement
            // Group combat - highly disciplined, one attacker at a time
            meleeMax                    = 1,
            // Reaction
            reactionDelayMin            = 0.0f,
            reactionDelayMax            = 0.03f,
            recoverySpeed               = 1.8f,
            parryRecoilCooldown         = 2.2f,
            // Grapple - master Ringen, nearly impossible to restrain
            grappleEscapeOneHand        = 0.5f,     // escapes almost instantly
            grappleEscapeBothHands      = 1.5f,
            grappleThrowResistance      = 4.0f,     // very hard to throw
            dodgeWhenGrabbed            = true,     // actively fights and dodges while grabbed
            dodgeWhenWeaponGrabbed      = true,     // dodges even if you grab their weapon
            // Fear - stone cold, never cowers
            canBeFrightened             = false,     // a world-class fencer does NOT cower
            cowerDuration               = 0.0f,
            // Weapon retention - iron grip, extremely hard to disarm
            canBeDisarmedByGrab         = false,     // can't disarm by grabbing arm
            disarmForceRequired         = 4,         // massive force needed
            // Abilities
            rockThrowEnabled            = false,
            castMinMana                 = 999f,
            // Attack variety
            brainDifficulty             = 3,
        };

        public static HemaRatingProfile GetProfile(float rating)
        {
            rating = Mathf.Clamp(rating, 0f, 2500f);
            if (rating <= 1200f)
                return Lerp(Beginner, ClubFighter, Mathf.InverseLerp(0f, 1200f, rating));
            return Lerp(ClubFighter, WorldClass, Mathf.InverseLerp(1200f, 2200f, Mathf.Min(rating, 2200f)));
        }

        private static HemaRatingProfile Lerp(HemaRatingProfile a, HemaRatingProfile b, float t)
        {
            return new HemaRatingProfile
            {
                rating                      = Mathf.Lerp(a.rating, b.rating, t),
                attackCooldownMin           = Mathf.Lerp(a.attackCooldownMin, b.attackCooldownMin, t),
                attackCooldownMax           = Mathf.Lerp(a.attackCooldownMax, b.attackCooldownMax, t),
                attackBehindChance          = Mathf.Lerp(a.attackBehindChance, b.attackBehindChance, t),
                attackMaxAngle              = Mathf.Lerp(a.attackMaxAngle, b.attackMaxAngle, t),
                attackTurnSpeedMult         = Mathf.Lerp(a.attackTurnSpeedMult, b.attackTurnSpeedMult, t),
                attackAnimSpeed             = Mathf.Lerp(a.attackAnimSpeed, b.attackAnimSpeed, t),
                attackRangePrecision        = Mathf.Lerp(a.attackRangePrecision, b.attackRangePrecision, t),
                weaponReachRatio            = Mathf.Lerp(a.weaponReachRatio, b.weaponReachRatio, t),
                minimumWeaponMassMult       = Mathf.Lerp(a.minimumWeaponMassMult, b.minimumWeaponMassMult, t),
                damageToCancel              = Mathf.Lerp(a.damageToCancel, b.damageToCancel, t),
                riposteChance               = Mathf.Lerp(a.riposteChance, b.riposteChance, t),
                recoilChance                = Mathf.Lerp(a.recoilChance, b.recoilChance, t),
                riposteDelayMin             = Mathf.Lerp(a.riposteDelayMin, b.riposteDelayMin, t),
                riposteDelayMax             = Mathf.Lerp(a.riposteDelayMax, b.riposteDelayMax, t),
                riposteSpeedModifier        = Mathf.Lerp(a.riposteSpeedModifier, b.riposteSpeedModifier, t),
                shieldRiposteChance         = Mathf.Lerp(a.shieldRiposteChance, b.shieldRiposteChance, t),
                riposteFatigueRecoil        = Mathf.Lerp(a.riposteFatigueRecoil, b.riposteFatigueRecoil, t),
                riposteFatigueRiposte       = Mathf.Lerp(a.riposteFatigueRiposte, b.riposteFatigueRiposte, t),
                damagedIgnoreDefenseWindow  = Mathf.Lerp(a.damagedIgnoreDefenseWindow, b.damagedIgnoreDefenseWindow, t),
                dodgeEnabled                = t < 0.75f ? a.dodgeEnabled : b.dodgeEnabled,
                sideDodgeEnabled            = t > 0.3f ? b.sideDodgeEnabled : a.sideDodgeEnabled,
                parryReactionWindow         = Mathf.Lerp(a.parryReactionWindow, b.parryReactionWindow, t),
                riposteBlockRequirement     = Mathf.Lerp(a.riposteBlockRequirement, b.riposteBlockRequirement, t),
                parryAdjustSpeed            = Mathf.Lerp(a.parryAdjustSpeed, b.parryAdjustSpeed, t),
                dangerDecreaseTime          = Mathf.Lerp(a.dangerDecreaseTime, b.dangerDecreaseTime, t),
                defenseTurnSpeedRatio       = Mathf.Lerp(a.defenseTurnSpeedRatio, b.defenseTurnSpeedRatio, t),
                parryDetectionRadius        = Mathf.Lerp(a.parryDetectionRadius, b.parryDetectionRadius, t),
                parryHorizontalMaxAngle     = Mathf.Lerp(a.parryHorizontalMaxAngle, b.parryHorizontalMaxAngle, t),
                parryCircleRadius           = Mathf.Lerp(a.parryCircleRadius, b.parryCircleRadius, t),
                parryCircleHeight           = Mathf.Lerp(a.parryCircleHeight, b.parryCircleHeight, t),
                physicCullBlockMinimum      = Mathf.Lerp(a.physicCullBlockMinimum, b.physicCullBlockMinimum, t),
                heldDefenseMinRadius        = Mathf.Lerp(a.heldDefenseMinRadius, b.heldDefenseMinRadius, t),
                heldDefenseMaxRadius        = Mathf.Lerp(a.heldDefenseMaxRadius, b.heldDefenseMaxRadius, t),
                longDefenseMinRadius        = Mathf.Lerp(a.longDefenseMinRadius, b.longDefenseMinRadius, t),
                longDefenseMaxRadius        = Mathf.Lerp(a.longDefenseMaxRadius, b.longDefenseMaxRadius, t),
                oneHandUsesIK               = t < 0.75f ? a.oneHandUsesIK : b.oneHandUsesIK,
                incomingAttackSpeedMin      = Mathf.Lerp(a.incomingAttackSpeedMin, b.incomingAttackSpeedMin, t),
                incomingAttackSpeedMax      = Mathf.Lerp(a.incomingAttackSpeedMax, b.incomingAttackSpeedMax, t),
                feintChance                 = Mathf.Lerp(a.feintChance, b.feintChance, t),
                feintCooldown               = Mathf.Lerp(a.feintCooldown, b.feintCooldown, t),
                retaliateChance             = Mathf.Lerp(a.retaliateChance, b.retaliateChance, t),
                meleeSafeDistance            = Mathf.Lerp(a.meleeSafeDistance, b.meleeSafeDistance, t),
                preferredEngageDistance      = Mathf.Lerp(a.preferredEngageDistance, b.preferredEngageDistance, t),
                tooCloseDistance             = Mathf.Lerp(a.tooCloseDistance, b.tooCloseDistance, t),
                strafeDelayMin              = Mathf.Lerp(a.strafeDelayMin, b.strafeDelayMin, t),
                strafeDelayMax              = Mathf.Lerp(a.strafeDelayMax, b.strafeDelayMax, t),
                stanceHoldTimeMin           = Mathf.Lerp(a.stanceHoldTimeMin, b.stanceHoldTimeMin, t),
                stanceHoldTimeMax           = Mathf.Lerp(a.stanceHoldTimeMax, b.stanceHoldTimeMax, t),
                backwardSpeedMult           = Mathf.Lerp(a.backwardSpeedMult, b.backwardSpeedMult, t),
                strafeSpeedMult             = Mathf.Lerp(a.strafeSpeedMult, b.strafeSpeedMult, t),
                meleeMax                    = Mathf.RoundToInt(Mathf.Lerp(a.meleeMax, b.meleeMax, t)),
                reactionDelayMin            = Mathf.Lerp(a.reactionDelayMin, b.reactionDelayMin, t),
                reactionDelayMax            = Mathf.Lerp(a.reactionDelayMax, b.reactionDelayMax, t),
                recoverySpeed               = Mathf.Lerp(a.recoverySpeed, b.recoverySpeed, t),
                parryRecoilCooldown         = Mathf.Lerp(a.parryRecoilCooldown, b.parryRecoilCooldown, t),
                grappleEscapeOneHand        = Mathf.Lerp(a.grappleEscapeOneHand, b.grappleEscapeOneHand, t),
                grappleEscapeBothHands      = Mathf.Lerp(a.grappleEscapeBothHands, b.grappleEscapeBothHands, t),
                grappleThrowResistance      = Mathf.Lerp(a.grappleThrowResistance, b.grappleThrowResistance, t),
                dodgeWhenGrabbed            = t > 0.4f ? b.dodgeWhenGrabbed : a.dodgeWhenGrabbed,
                dodgeWhenWeaponGrabbed      = t > 0.4f ? b.dodgeWhenWeaponGrabbed : a.dodgeWhenWeaponGrabbed,
                canBeFrightened             = t < 0.8f ? a.canBeFrightened : b.canBeFrightened,
                cowerDuration               = Mathf.Lerp(a.cowerDuration, b.cowerDuration, t),
                canBeDisarmedByGrab         = t < 0.8f ? a.canBeDisarmedByGrab : b.canBeDisarmedByGrab,
                disarmForceRequired         = Mathf.RoundToInt(Mathf.Lerp(a.disarmForceRequired, b.disarmForceRequired, t)),
                // Abilities - static, overridden at runtime by ModOption
                rockThrowEnabled            = false,
                castMinMana                 = 999f,
                brainDifficulty             = 3,
            };
        }
    }
}
