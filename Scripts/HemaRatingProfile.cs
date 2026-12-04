namespace HemaAI
{
    public struct HemaRatingProfile
    {
        public float rating;

        // ATTACK TIMING
        public float attackCooldownMin;        // BrainModuleAttack.minMaxTimeBetweenAttack.x
        public float attackCooldownMax;        // BrainModuleAttack.minMaxTimeBetweenAttack.y
        public float attackBehindChance;       // BrainModuleAttack.minAttackBehindChance

        // ATTACK QUALITY - committed cuts vs wild sweeping
        public float attackMaxAngle;           // BrainModuleMelee.attackMaxAngle (default 45)
        public float attackTurnSpeedMult;      // BrainModuleMelee.attackTurnSpeedMultiplier
        public float attackAnimSpeed;          // BrainModuleMelee.animationSpeedMultiplier
        public float attackRangePrecision;     // BrainModuleMelee.maxRangeDelta
        public float weaponReachRatio;         // BrainModuleMelee.weaponReachRatio - how much of weapon's length is used (default 0.75)
        public float minimumWeaponMassMult;    // BrainModuleMelee.minimumWeaponMassMultiplier - heavy weapon handling skill (default 0.7)

        // ATTACK COMMITMENT - how much damage needed to interrupt a swing
        public float damageToCancel;           // BrainModuleMelee.minimumDamageToCancelAttack (default 5-8)

        // RIPOSTE - the core HEMA counter-attack after parry
        public float riposteChance;            // BrainModuleMelee.recoilNothingRiposteChance.y
        public float recoilChance;             // BrainModuleMelee.recoilNothingRiposteChance.x
        public float riposteDelayMin;          // BrainModuleMelee.minMaxRiposteDelay.x
        public float riposteDelayMax;          // BrainModuleMelee.minMaxRiposteDelay.y
        public float riposteSpeedModifier;     // BrainModuleMelee.riposteSpeedAdditiveModifier
        public float shieldRiposteChance;      // BrainModuleDefense.shieldRiposteChance
        public float riposteFatigueRecoil;     // BrainModuleMelee.recoilNothingRiposteModifier.x - added per consecutive riposte
        public float riposteFatigueRiposte;    // BrainModuleMelee.recoilNothingRiposteModifier.y - added per consecutive riposte

        // DEFENSE COMPOSURE - deliberate vs panicked
        public float damagedIgnoreDefenseWindow; // BrainModuleMelee.damagedIgnoreDefenseWindow
        public bool dodgeEnabled;              // BrainModuleDefense.dodgeEnabled
        public bool sideDodgeEnabled;          // BrainModuleDefense.sideDodgeEnabled - lateral step evasion (HEMA offline step)
        public float parryReactionWindow;      // BrainModuleDefense.aboutToBeHitTiming
        public float riposteBlockRequirement;  // BrainModuleDefense.riposteBlockRequirement
        public float parryAdjustSpeed;         // BrainModuleDefense.parryAdjustSpeed
        public float dangerDecreaseTime;       // BrainModuleDefense.dangerLevelDecreaseTime
        public float defenseTurnSpeedRatio;    // BrainModuleDefense.turnSpeedRatio - commitment to guard facing (default 1.0)

        // PARRY DETECTION GEOMETRY - where/how an incoming attack even
        // registers as parry-able, independent of reaction-time tuning above.
        // Base-game defaults are tuned around a one-handed weapon; a real
        // committed two-handed HEMA cut can fall outside them entirely.
        public float parryDetectionRadius;     // BrainModuleDefense.parryDetectionRadius (default 5)
        public float parryHorizontalMaxAngle;  // BrainModuleDefense.parryHorizontalMaxAngle (default 60)
        public float parryCircleRadius;        // BrainModuleDefense.parryCircleRadius (default 0.6)
        public float parryCircleHeight;        // BrainModuleDefense.parryCircleHeight (default 0.35)
        public float physicCullBlockMinimum;   // BrainModuleMelee.physicCullBlockMinimum - below this incoming
                                                // weapon speed a block collision may be culled/ignored (default 0.1)

        // DEFENSE RANGE / IK STYLE - found via analysis of Palpatine's
        // "Expert" reference brain (Nexus, personal-use analysis only,
        // not copied verbatim): the base game gates one-hand/shield
        // defense to a narrow radius band regardless of rating. Widening
        // it lets a skilled fighter defend across the whole practical
        // range instead of only when a threat happens to fall in a
        // narrow ring around them.
        public float heldDefenseMinRadius;     // BrainModuleDefense.heldDefenseMinRadius (default 0.5)
        public float heldDefenseMaxRadius;     // BrainModuleDefense.heldDefenseMaxRadius (default 2.0)
        public float longDefenseMinRadius;     // BrainModuleDefense.longDefenseMinRadius (default 1.0)
        public float longDefenseMaxRadius;     // BrainModuleDefense.longDefenseMaxRadius (default 5.0)
        public bool oneHandUsesIK;             // BrainModuleDefense.oneHandUsesIK - Palpatine's Expert turns this
                                                // OFF, relying on animation poses instead of IK for one-hand block;
                                                // untested by us yet, gated to the top tier only until confirmed on device

        // STANCE INCOMING-ATTACK-SPEED WINDOW - StanceDefenseSettings
        // lives on the MeleeStanceData asset itself (shared per weapon
        // style), not on a per-creature BrainModule. Reference value
        // {2.5, 6.0} taken from Two Handed Enemies Remaster's analysis.
        public float incomingAttackSpeedMin;   // MeleeStanceData.defenseSettings.minMaxIncomingAttackSpeed.x
        public float incomingAttackSpeedMax;   // MeleeStanceData.defenseSettings.minMaxIncomingAttackSpeed.y

        // FEINTS - a real HEMA fencer baits a bad parry before landing
        // the true attack. Found via decompiling AdaptiveAI (personal-use
        // analysis of a Nexus mod, logic reimplemented natively, not
        // copied): fire the same "Attack" animator trigger a real swing
        // uses, hold it just long enough to visually read as a real
        // wind-up, then reset it before commitment and throw the real
        // attack a beat later. No new animation content needed - it
        // reuses the existing attack anticipation pose.
        public float feintChance;              // 0-1 roll per eligible attack opportunity
        public float feintCooldown;             // min seconds between feints, per enemy

        // RETALIATE WHEN HIT - found via decompiling SharpAI (Nexus mod,
        // personal-use analysis, logic reimplemented natively, not
        // copied): on taking a hit, chance to immediately counter-attack
        // through the pain instead of only ever recovering passively.
        // Distinct from the existing riposte-after-block system, which
        // only triggers on a successful block, not on actually being hit.
        public float retaliateChance;          // 0-1 roll per hit taken

        // DISTANCE / MEASURE
        public float meleeSafeDistance;         // BrainModuleMelee.meleeSafeDistance
        public float preferredEngageDistance;   // BrainModuleMove.runDistance
        public float tooCloseDistance;          // BrainModuleMove.tooCloseDistance

        // FOOTWORK / STANCE
        public float strafeDelayMin;           // BrainModuleMove.strafeMinDelay
        public float strafeDelayMax;           // BrainModuleMove.strafeMaxDelay
        public float stanceHoldTimeMin;        // BrainModuleStance.minMaxTimeBetweenChangeSubStance.x
        public float stanceHoldTimeMax;        // BrainModuleStance.minMaxTimeBetweenChangeSubStance.y
        public float backwardSpeedMult;        // BrainModuleMove.locomotionBackwardSpeedMultiplier - retreat quality
        public float strafeSpeedMult;          // BrainModuleMove.locomotionStrafeSpeedMultiplier - lateral movement quality

        // GROUP COMBAT (KCD: CombatAutoAttackDelayIncreasePerAttacker)
        public int meleeMax;                   // BrainModuleMelee.meleeMax - max enemies attacking at once (default 2-3)

        // REACTION / RECOVERY
        public float reactionDelayMin;         // BrainModuleDetection.minMaxTouchReactDelay.x
        public float reactionDelayMax;         // BrainModuleDetection.minMaxTouchReactDelay.y
        public float recoverySpeed;            // BrainModuleHitReaction.recoverySpeed
        public float parryRecoilCooldown;      // BrainModuleHitReaction.parryRecoilCooldown

        // GRAPPLE / RINGEN - fighting back while grabbed
        // Default game: enemies switch to Flee stance and flop around.
        // HEMA Ringen: fighters struggle, dodge, and escape quickly.
        public float grappleEscapeOneHand;     // BrainModuleGrabbed.freeOneHandDelay - seconds to free one hand (default 2.0)
        public float grappleEscapeBothHands;   // BrainModuleGrabbed.freeBothHandDelay - seconds to fully escape (default 5.0)
        public float grappleThrowResistance;   // BrainModuleGrabbed.grabThrowMinVelocity - min velocity to be thrown (default 2.0)
        public bool dodgeWhenGrabbed;          // BrainModuleDefense.dodgeWhenGrabbed - can dodge while being held (default false)
        public bool dodgeWhenWeaponGrabbed;    // BrainModuleDefense.dodgeWhenWeaponGrabbed - dodge when weapon grabbed (default false)

        // FEAR / MORALE (from Project Buhurt boss AI concept)
        public bool canBeFrightened;           // BrainModuleFear.receiving - whether this fighter can cower (default true)
        public float cowerDuration;            // BrainModuleFear.cowerDuration - how long they cower if frightened (default 10.0)

        // WEAPON RETENTION (from Project Buhurt disarm resistance concept)
        public bool canBeDisarmedByGrab;       // BrainModuleEquipment.allowArmGrabDisarm (default true)
        public int disarmForceRequired;        // BrainModuleEquipment.grabDisarmPushLevel - force needed to disarm (default 2)

        // ABILITY CONTROL - keep fights as clean melee
        public bool rockThrowEnabled;          // BrainModuleThrow.rockThrowEnabled (default true - OFF for HEMA)
        public float castMinMana;              // BrainModuleCast.minMana - 999 = effectively disabled

        // ATTACK VARIETY (difficulty gate for animation types)
        public int brainDifficulty;            // BrainData.difficulty - gates thrusts/lunges
    }
}
