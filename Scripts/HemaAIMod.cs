using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ThunderRoad;

namespace HemaAI
{
    // ThunderScript is in the ThunderRoad assembly (AOT compiled on Quest via IL2CPP + HybridCLR).
    // ModManager holds loaded scripts in a ThunderScript-typed list and calls these methods
    // through that base-typed reference, so they must be 'override' (virtual dispatch), not
    // 'new' (compile-time hiding) - confirmed by device testing: 'new' methods here were never
    // invoked at all, with no exception, because a base-typed caller can't see them.

    public class HemaAIMod : ThunderScript
    {
        // Device log (2026-07-14) showed two DIFFERENT bugs in sequence for these two float
        // sliders:
        //  1) Plain [ModOption(name, tooltip)] with no value source -> "Could not find
        //     default value ... falling back to default index: -1", then the field's actual
        //     value got corrupted to a small index-like number.
        //  2) Fixed with a valueSourceName pointing at a static ModOptionFloat[] array ->
        //     compiled and loaded, but crashed with "System.ExecutionEngineException:
        //     GetFieldDeclaringTypeIndexAndFieldIndexByName can't find field" - a HybridCLR
        //     interpreter limitation resolving a field by name against our mod's assembly at
        //     runtime, not a shape mismatch.
        // ModOptionFloatValues(min, max, step) sidesteps both: the whole range is embedded
        // directly in the attribute's own constructor arguments (no secondary field lookup),
        // and it gives the options UI a concrete, evenly-stepped series to reconcile the
        // field's default against.
        [ModOptionSlider]
        [ModOptionFloatValues(0f, 2200f, 100f)]
        [ModOption("HEMA Rating", "Enemy skill rating (0 = beginner, 2200 = world-class)")]
        public static float hemaRating = 1200f;

        [ModOption("Active Blade Check", "Enemies wait while you're mid-swing")]
        public static bool enableActiveBladeCheck = true;

        [ModOption("Habit Tracking", "Enemies adapt defense to your attack patterns")]
        public static bool enableHabitTracking = true;

        [ModOption("Recovery Punish", "Enemies counter-attack when you miss")]
        public static bool enableRecoveryPunish = true;

        [ModOption("Feints", "Enemies bait a false attack before the real one, at higher ratings")]
        public static bool enableFeinting = true;

        [ModOption("Retaliate When Hit", "Enemies may counter-attack immediately after taking a hit, not just after blocking")]
        public static bool enableRetaliate = true;

        [ModOption("Threat Dodge", "Enemies step back from a fast incoming strike when their normal dodge is off")]
        public static bool enableThreatDodge = true;

        [ModOptionSlider]
        [ModOptionFloatValues(0.5f, 8f, 0.5f)]
        [ModOption("Swing Speed Threshold", "Hand speed that counts as a swing (m/s)")]
        public static float swingSpeedThreshold = 3.0f;

        // Ability control
        [ModOption("Disable Enemy Abilities", "Enemies fight melee only - no rock throwing, no spells")]
        public static bool disableEnemyAbilities = true;

        [ModOption("Disable Player Spells", "Locks out your spells and telekinesis for authentic HEMA sparring")]
        public static bool disablePlayerAbilities = false;

        // Training HUD
        [ModOption("Show Training HUD", "Body-anchored panel showing HEMA drills for your current weapon - peek up and to the left to view it")]
        public static bool showTrainingHud = true;

        // Immersion
        [ModOption("Disable All Slow-Mo", "Forces normal game speed every frame - counters Temporal Riposte and any other time-dilation source. Caution: may also cancel legitimate slow-mo from menus/pausing, since it can't tell those apart from combat slow-mo. On by default since the in-game skill toggle for Temporal Riposte doesn't reliably stick - turn this off here if you want combat slow-mo back.")]
        public static bool disableAllSlowMo = true;

        private ModManager.ModData _modData;
        private PlayerStateTracker _playerTracker;
        private HemaTrainingHud _trainingHud;
        private readonly List<Creature> _trackedEnemies = new List<Creature>();
        private HemaRatingProfile _baseProfile;
        private readonly Dictionary<string, BrainData> _brainCache = new Dictionary<string, BrainData>();
        private bool _isAttackSuppressed;
        private bool _isRecoveryWindowOpen;
        private int _lastHabitCount;
        private readonly Dictionary<Creature, float> _lastFeintTime = new Dictionary<Creature, float>();
        private readonly Dictionary<Creature, float> _lastThreatDodgeTime = new Dictionary<Creature, float>();
        private float _lastCleanupTime;

        // Which HEMA style the training HUD should show - driven by the container that
        // spawned the current sparring wave (e.g. "HemaFighter_Longsword"), not by whatever
        // the player happens to be holding, so drills stay tied to the wave you picked from
        // the wave book. Falls back to held-item detection (HemaWeaponTracker) inside
        // HemaTrainingHud until a HEMA wave has actually spawned an enemy.
        private const string HemaContainerPrefix = "HemaFighter_";
        private string _activeWaveStyle;

        private static string ExtractHemaStyle(Creature creature)
        {
            string containerId = creature.container != null ? creature.container.containerID : null;
            if (string.IsNullOrEmpty(containerId) || !containerId.StartsWith(HemaContainerPrefix)) return null;
            return containerId.Substring(HemaContainerPrefix.Length);
        }

        public override void ScriptLoaded(ModManager.ModData modData)
        {
            base.ScriptLoaded(modData);
            Debug.Log("[HemaAI][CHECKPOINT] ScriptLoaded ENTER");
            _modData = modData;
            Debug.Log($"[HemaAI][CHECKPOINT] ModData.fullPath = {modData?.fullPath ?? "NULL"}");
            _playerTracker = new PlayerStateTracker();
            _trainingHud = new HemaTrainingHud(modData?.fullPath);
            _baseProfile = HemaRatingMapper.GetProfile(hemaRating);
            Debug.Log($"[HemaAI][CHECKPOINT] ModOption values at load - hemaRating={hemaRating}, showTrainingHud={showTrainingHud}, disableEnemyAbilities={disableEnemyAbilities}");

            // Try to subscribe to EventManager if available (may silently fail on some builds)
            try
            {
                EventManager.onCreatureSpawn += OnCreatureSpawn;
                EventManager.onCreatureHit += OnCreatureHit;
                Debug.Log("[HemaAI] Loaded v0.3.0 - EventManager hooked");
            }
            catch
            {
                // EventManager not available - falling back to Creature.all polling in ScriptUpdate
                Debug.Log("[HemaAI] Loaded v0.3.0 - polling fallback");
            }
            Debug.Log("[HemaAI][CHECKPOINT] ScriptLoaded EXIT");
        }

        public override void ScriptEnable()
        {
            base.ScriptEnable();
            Debug.Log("[HemaAI][Lifecycle] ScriptEnable");
        }

        public override void ScriptDisable()
        {
            base.ScriptDisable();
            Debug.Log("[HemaAI][Lifecycle] ScriptDisable ENTER");
            try { EventManager.onCreatureSpawn -= OnCreatureSpawn; } catch { }
            try { EventManager.onCreatureHit -= OnCreatureHit; } catch { }
            _trackedEnemies.Clear();
            _brainCache.Clear();
            _playerTracker = null;
            _trainingHud?.Destroy();
            _trainingHud = null;
            Debug.Log("[HemaAI] Disabled");
        }

        public override void ScriptUnload()
        {
            base.ScriptUnload();
            Debug.Log("[HemaAI][Lifecycle] ScriptUnload");
            ScriptDisable();
        }

        private bool _firstUpdateLogged;
        private float _lastHeartbeatTime;

        // Called by game every frame
        public override void ScriptUpdate()
        {
            base.ScriptUpdate();
            if (!_firstUpdateLogged)
            {
                _firstUpdateLogged = true;
                Debug.Log("[HemaAI][Lifecycle] ScriptUpdate is running (first call)");
            }

            // Found the real mechanism by reading Skill_TemporalRiposte.json: its actual
            // C# type is ThunderRoad.Skill.Spell.SkillSlowingParry, which applies a STATUS
            // EFFECT (statusId "Slowed") to whichever creature triggers it - not a global
            // Time.timeScale/TimeManager change at all. That's why neither of the previous
            // two approaches touched it. StatusManager (real local source, fully
            // implemented, not a redacted stub) exposes Clear(entity, statusId) directly -
            // strip the status the instant it appears, from the player and every tracked
            // enemy, rather than fighting a time-scale symptom that was never the actual
            // cause. Kept the TimeManager/timeScale calls too as a harmless safety net in
            // case some other source uses those paths.
            if (disableAllSlowMo)
            {
                if (StatusManager.Instance != null)
                {
                    // Iterate every creature currently in the scene, not just our
                    // rating-tracked enemies - the "Slowed" status could in principle land
                    // on any creature (or the player), and this check is cheap enough to run
                    // unconditionally every frame while the toggle is on.
                    foreach (Creature creature in Creature.all)
                    {
                        if (creature == null) continue;
                        if (StatusManager.Instance.Has(creature, "Slowed"))
                        {
                            StatusManager.Instance.Clear(creature, "Slowed");
                            Debug.Log($"[HemaAI][SlowMo] Cleared 'Slowed' status from {(creature.isPlayer ? "player" : creature.data?.name ?? creature.name)}");
                        }
                    }
                }

                TimeManager.StopSlowMotion();
                if (Time.timeScale != 1f)
                {
                    Debug.Log($"[HemaAI][SlowMo] Time.timeScale was {Time.timeScale:F2}, forcing back to 1.0");
                    Time.timeScale = 1f;
                }
            }

            // Poll Creature.all as fallback (and primary when EventManager isn't hooked)
            PollForNewCreatures();

            // Periodic heartbeat so logcat shows live state even with nothing changing
            if (Time.time - _lastHeartbeatTime > 5.0f)
            {
                _lastHeartbeatTime = Time.time;
                Debug.Log($"[HemaAI][Lifecycle][Heartbeat] playerTracked={(_playerTracker?.Player != null)} enemies={_trackedEnemies.Count} hudBuilt={_trainingHud?.Visible.ToString() ?? "no-hud"} rating={hemaRating:F0}");
            }

            if (_playerTracker == null || _playerTracker.Player == null) return;

            _baseProfile = HemaRatingMapper.GetProfile(hemaRating);
            _playerTracker.Update(swingSpeedThreshold);

            if (enableActiveBladeCheck) UpdateActiveBladeCheck();
            if (enableRecoveryPunish)   UpdateRecoveryPunish();
            if (enableHabitTracking)    UpdateDefenseBias();
            if (enableFeinting)         UpdateFeinting();
            if (enableThreatDodge)      UpdateThreatDodge();

            // Player ability control - handled here so it can be toggled at runtime
            UpdatePlayerAbilities();

            if (_trainingHud != null)
            {
                _trainingHud.Update(_playerTracker.Player, _activeWaveStyle);
                _trainingHud.Visible = showTrainingHud;
            }

            if (Time.time - _lastCleanupTime > 2.0f)
            {
                int before = _trackedEnemies.Count;
                _trackedEnemies.RemoveAll(c => c == null || c.isKilled);
                if (_trackedEnemies.Count != before)
                    Debug.Log($"[HemaAI][Enemy] Cleanup removed {before - _trackedEnemies.Count} dead/null enemies, {_trackedEnemies.Count} remain");
                _lastCleanupTime = Time.time;
            }
        }

        public override void ScriptFixedUpdate() { base.ScriptFixedUpdate(); }
        public override void ScriptLateUpdate()  { base.ScriptLateUpdate(); }

        // Creature tracking (both EventManager hook and Creature.all polling)

        private void OnCreatureSpawn(Creature creature)
        {
            HandleNewCreature(creature);
        }

        private void PollForNewCreatures()
        {
            // Creature.all confirmed: Creature.cs line 244
            foreach (Creature creature in Creature.all)
            {
                if (creature == null) continue;
                if (creature.isPlayer)
                {
                    if (_playerTracker != null && _playerTracker.Player == null)
                    {
                        _playerTracker.SetPlayer(creature);
                        Debug.Log("[HemaAI] Player tracked via poll");
                    }
                    continue;
                }
                if (_trackedEnemies.Contains(creature)) continue;
                if (!creature.loaded) continue;

                HandleNewCreature(creature);
            }
        }

        private void HandleNewCreature(Creature creature)
        {
            if (creature == null) return;

            if (creature.isPlayer)
            {
                if (_playerTracker != null)
                {
                    _playerTracker.SetPlayer(creature);
                    Debug.Log("[HemaAI] Player tracked");
                }
                return;
            }

            if (_trackedEnemies.Contains(creature)) return;

            HemaRatingProfile profile = HemaRatingMapper.GetProfile(hemaRating);

            // Override ability settings based on current ModOption toggle
            if (disableEnemyAbilities)
            {
                profile.rockThrowEnabled = false;
                profile.castMinMana      = 999f;
            }
            else
            {
                profile.rockThrowEnabled = true;
                profile.castMinMana      = 5f;  // vanilla default
            }

            if (HemaEnemyModifier.Apply(creature, profile))
            {
                _trackedEnemies.Add(creature);

                string waveStyle = ExtractHemaStyle(creature);
                if (waveStyle != null)
                {
                    _activeWaveStyle = waveStyle;
                    Debug.Log($"[HemaAI][Wave] Active wave style set from container -> '{waveStyle}'");
                }

                Debug.Log($"[HemaAI][Enemy] Rating {hemaRating:F0} -> {creature.data?.name ?? creature.name}");
                LogBrainDiagnostics(creature);
            }
            else
            {
                Debug.Log($"[HemaAI][Enemy] Apply FAILED for creature '{creature.data?.name ?? creature.name}', brainId='{creature.data?.brainId ?? "NULL"}'");
            }
        }

        // Stage 2 Phase 0 diagnostic: one-shot dump of whatever's actually configured on
        // this creature's Brain right now, so we know whether "stumble instead of parry"
        // and "just the normal cut" are a data/config problem (parryEnabled off, thin
        // attack lists) before writing any behavior-tuning code. Every field read here
        // (Brain.instance, BrainModuleDefense.*, BrainModuleStance.currentStanceData)
        // was verified against the real compiled ThunderRoad.dll via dnfile - the shipped
        // SDK stubs for Brain and BrainModuleStance don't declare these, so the two
        // fields were added as compile stand-ins (see Brain.cs / BrainModuleStance.cs).
        private static void LogBrainDiagnostics(Creature creature)
        {
            BrainData brainData = creature.brain != null ? creature.brain.instance : null;
            if (brainData == null)
            {
                Debug.Log("[HemaAI][Brain] No BrainData instance on this creature - skipping diagnostic.");
                return;
            }

            BrainModuleDefense defense = brainData.GetModule<BrainModuleDefense>(false);
            string defenseLine = defense == null
                ? "no BrainModuleDefense"
                : $"parryEnabled={defense.parryEnabled} dodgeEnabled={defense.dodgeEnabled} " +
                  $"riposteBlockRequirement={defense.riposteBlockRequirement:F2} parryDetectionRadius={defense.parryDetectionRadius:F2} " +
                  $"parryHorizontalMaxAngle={defense.parryHorizontalMaxAngle:F0} parryCircleRadius={defense.parryCircleRadius:F2} " +
                  $"parryCircleHeight={defense.parryCircleHeight:F2}";

            BrainModuleMelee meleeModule = brainData.GetModule<BrainModuleMelee>(false);
            string meleeLine = meleeModule == null
                ? "no BrainModuleMelee"
                : $"physicCullBlockMinimum={meleeModule.physicCullBlockMinimum:F2}";

            BrainModuleStance stanceModule = brainData.GetModule<BrainModuleStance>(false);
            MeleeStanceData meleeStance = stanceModule?.currentStanceData as MeleeStanceData;
            string stanceLine = stanceModule == null
                ? "no BrainModuleStance"
                : meleeStance == null
                    ? $"currentStanceData is not a MeleeStanceData (id={stanceModule.currentStanceData?.id ?? "NULL"})"
                    : $"stanceId={meleeStance.id} openingAttacks={meleeStance.openingAttacks.Count} " +
                      $"chainAttacks={meleeStance.chainAttacks.Count} ripostes={meleeStance.ripostes.Count} " +
                      $"alternateAttackSides={meleeStance.alternateAttackSides}";

            Debug.Log($"[HemaAI][Brain][Diag] difficulty={brainData.difficulty} | {defenseLine} | {meleeLine} | {stanceLine}");
        }

        // Player ability control
        // The player uses Mana component and SpellCaster - we can disable them via the creature
        private float _playerAbilityCheckInterval;

        private bool _firstAbilityCheckLogged;
        private bool? _lastSpellDisableApplied;
        private Creature _lastSpellDisableTarget;

        private void UpdatePlayerAbilities()
        {
            if (_playerTracker?.Player == null) return;
            if (!_firstAbilityCheckLogged)
            {
                _firstAbilityCheckLogged = true;
                Debug.Log($"[HemaAI][Player] UpdatePlayerAbilities first call, mana={(_playerTracker.Player.mana != null)}");
            }

            _playerAbilityCheckInterval -= Time.deltaTime;
            if (_playerAbilityCheckInterval > 0f) return;
            _playerAbilityCheckInterval = 1.0f; // check once per second

            Creature player = _playerTracker.Player;

            // Mana.casterLeft/casterRight are real SpellCaster components (Mana.cs, real
            // local source), and SpellCaster extends MonoBehaviour (SpellCaster.cs, real
            // local source) - so the standard Unity Behaviour.enabled toggle disables the
            // component's own update loop entirely, no undocumented API needed. This only
            // covers hand-cast spells; player telekinesis lives in SpellTelekinesis (a
            // SpellData, not tied to a brain module or this component), which isn't
            // reachable this way - left as a known gap, same as before.
            if (player.mana != null && (_lastSpellDisableApplied != disablePlayerAbilities || _lastSpellDisableTarget != player))
            {
                _lastSpellDisableApplied = disablePlayerAbilities;
                _lastSpellDisableTarget = player;
                bool castingEnabled = !disablePlayerAbilities;
                if (player.mana.casterLeft != null) player.mana.casterLeft.enabled = castingEnabled;
                if (player.mana.casterRight != null) player.mana.casterRight.enabled = castingEnabled;
                Debug.Log($"[HemaAI][Player] Spell casting {(castingEnabled ? "enabled" : "disabled")} (casterLeft={player.mana.casterLeft != null}, casterRight={player.mana.casterRight != null})");
            }

            // TK (telekinesis) is handled by BrainModuleDetection ignoreTouchByRagdollChance
            // and by BrainModulePlayer on the player brain - we can't easily disable the player's TK
            // The player's TK is in SpellTelekinesis which is a SpellData, not a brain module
            // Best approach: just leave it and let the player choose not to use it
        }

        // Feature helpers (cached brain lookup)

        private BrainData GetCachedBrain(Creature creature)
        {
            if (creature == null) return null;

            // Prefer the creature's own live BrainData instance -- the pooled runtime copy
            // actually driving its behavior right now. BrainData has real pooling machinery
            // (TakeFromPool/Instantiate, confirmed via dnfile) specifically so each spawned
            // creature gets its own copy instead of sharing the catalog template below, which
            // means every Update* method that used to call this and mutate the catalog object
            // could have been silently missing whatever enemy is actually on screen. Falls back
            // to the catalog template only if the live instance isn't assigned yet.
            if (creature.brain != null && creature.brain.instance != null) return creature.brain.instance;

            if (creature.data == null) return null;
            string brainId = creature.data.brainId;
            if (string.IsNullOrEmpty(brainId)) return null;
            if (!_brainCache.TryGetValue(brainId, out BrainData brain))
            {
                brain = Catalog.GetData<BrainData>(brainId);
                if (brain != null) _brainCache[brainId] = brain;
            }
            return brain;
        }

        private void UpdateActiveBladeCheck()
        {
            if (_playerTracker.IsPlayerSwinging && !_isAttackSuppressed)
            {
                Debug.Log("[HemaAI][Player] Swing started - suppressing enemy attacks");
                float suppress = Mathf.Lerp(1.0f, 3.0f, hemaRating / 2200f);
                foreach (Creature e in _trackedEnemies)
                {
                    if (e == null || e.isKilled) continue;
                    BrainData brain = GetCachedBrain(e);
                    if (brain == null) continue;
                    HemaEnemyModifier.SetAttackCooldown(brain,
                        _baseProfile.attackCooldownMin + suppress,
                        _baseProfile.attackCooldownMax + suppress);
                }
                _isAttackSuppressed = true;
            }
            else if (!_playerTracker.IsPlayerSwinging && _isAttackSuppressed)
            {
                Debug.Log("[HemaAI][Player] Swing ended - restoring enemy attack cooldowns");
                foreach (Creature e in _trackedEnemies)
                {
                    if (e == null || e.isKilled) continue;
                    BrainData brain = GetCachedBrain(e);
                    if (brain == null) continue;
                    HemaEnemyModifier.SetAttackCooldown(brain,
                        _baseProfile.attackCooldownMin, _baseProfile.attackCooldownMax);
                }
                _isAttackSuppressed = false;
            }
        }

        private void UpdateRecoveryPunish()
        {
            if (_playerTracker.IsPlayerInRecovery && !_isRecoveryWindowOpen)
            {
                float aggressiveness = Mathf.Lerp(0.3f, 1.0f, hemaRating / 2200f);
                Creature closest = FindClosestEnemy();
                if (closest == null) return;
                BrainData brain = GetCachedBrain(closest);
                if (brain == null) return;
                Debug.Log($"[HemaAI][Player] Recovery window open - punishing '{closest.data?.name ?? closest.name}'");
                HemaEnemyModifier.SetAttackCooldown(brain, 0.0f, Mathf.Lerp(0.8f, 0.2f, aggressiveness));
                HemaEnemyModifier.SetAttackBehindChance(brain, Mathf.Lerp(0.1f, 0.6f, aggressiveness));
                _isRecoveryWindowOpen = true;
            }
            else if (!_playerTracker.IsPlayerInRecovery && _isRecoveryWindowOpen)
            {
                Debug.Log("[HemaAI][Player] Recovery window closed - restoring cooldowns");
                foreach (Creature e in _trackedEnemies)
                {
                    if (e == null || e.isKilled) continue;
                    BrainData brain = GetCachedBrain(e);
                    if (brain == null) continue;
                    HemaEnemyModifier.SetAttackCooldown(brain,
                        _baseProfile.attackCooldownMin, _baseProfile.attackCooldownMax);
                    HemaEnemyModifier.SetAttackBehindChance(brain, _baseProfile.attackBehindChance);
                }
                _isRecoveryWindowOpen = false;
            }
        }

        private void UpdateDefenseBias()
        {
            int currentCount = _playerTracker.AttackCount;
            if (currentCount == _lastHabitCount) return;
            _lastHabitCount = currentCount;
            Debug.Log($"[HemaAI][Player] Habit tracker updated - attackCount={currentCount}, mostCommonZone={_playerTracker.MostCommonZone}");

            float[] weights = _playerTracker.ZoneWeights;
            float biasStrength = Mathf.Lerp(0.2f, 1.0f, hemaRating / 2200f);

            float highWeight = weights[(int)PlayerStateTracker.AttackZone.HighLeft]
                             + weights[(int)PlayerStateTracker.AttackZone.HighRight];
            float lowWeight  = weights[(int)PlayerStateTracker.AttackZone.LowLeft]
                             + weights[(int)PlayerStateTracker.AttackZone.LowRight];
            float heightBias = (highWeight - lowWeight) * biasStrength;

            float rightWeight = weights[(int)PlayerStateTracker.AttackZone.HighRight]
                              + weights[(int)PlayerStateTracker.AttackZone.LowRight];
            float leftWeight  = weights[(int)PlayerStateTracker.AttackZone.HighLeft]
                              + weights[(int)PlayerStateTracker.AttackZone.LowLeft];
            float sideBias   = (rightWeight - leftWeight) * biasStrength;

            float predictability = 0f;
            for (int i = 0; i < 5; i++) predictability = Mathf.Max(predictability, weights[i]);

            foreach (Creature e in _trackedEnemies)
            {
                if (e == null || e.isKilled) continue;
                BrainData brain = GetCachedBrain(e);
                if (brain == null) continue;
                var defense = brain.GetModule<BrainModuleDefense>(false);
                if (defense == null) continue;

                defense.parryCircleHeight = 0.35f + (heightBias * 0.25f);
                defense.parryHorizontalMaxAngle = 60f - Mathf.Lerp(0f, 20f, predictability * biasStrength);
                defense.parryCircleRadius = 0.6f + (Mathf.Abs(sideBias) * 0.15f);
            }
        }

        // Found via decompiling AdaptiveAI's NeuralAdaptiveAI.cs (Nexus mod, personal-use
        // analysis only, logic reimplemented natively here, not copied): fire the same "Attack"
        // animator trigger a real swing uses, hold it just long enough to visually read as a
        // real wind-up, reset it before the attack actually commits, then throw the real attack
        // a beat later. Needs no new animation content - it's the existing attack anticipation
        // pose, aborted early.
        private void UpdateFeinting()
        {
            if (_baseProfile.feintChance <= 0f || _playerTracker.Player == null) return;

            foreach (Creature e in _trackedEnemies)
            {
                if (e == null || e.isKilled || e.brain == null || e.brain.isAttacking) continue;
                if (_lastFeintTime.TryGetValue(e, out float lastTime) &&
                    Time.time - lastTime < _baseProfile.feintCooldown) continue;

                BrainData brain = GetCachedBrain(e);
                var melee = brain?.GetModule<BrainModuleMelee>(false);
                if (melee == null || melee.meleeIdle == null) continue;

                float distance = Vector3.Distance(e.transform.position, _playerTracker.Player.transform.position);
                if (distance > _baseProfile.meleeSafeDistance) continue;

                if (Random.value < _baseProfile.feintChance)
                {
                    _lastFeintTime[e] = Time.time;
                    e.StartCoroutine(PerformFeint(e, melee));
                    Debug.Log($"[HemaAI][Feint] '{e.data?.name ?? e.name}' feinting");
                }
            }
        }

        private IEnumerator PerformFeint(Creature creature, BrainModuleMelee melee)
        {
            if (creature == null || creature.animator == null) yield break;

            creature.animator.SetTrigger("Attack");
            yield return new WaitForSeconds(0.15f);

            if (creature == null || creature.isKilled) yield break;
            creature.animator.ResetTrigger("Attack");

            yield return new WaitForSeconds(Random.Range(0.2f, 0.5f));

            if (creature != null && !creature.isKilled && creature.brain != null && !creature.brain.isAttacking)
            {
                melee.PlayRandomAttack();
            }
        }

        // Found via decompiling SharpAI (Nexus mod, personal-use analysis, logic reimplemented
        // natively here, not copied): when hit, chance to immediately counter-attack through the
        // pain rather than only ever recovering passively. Distinct from the existing riposte
        // system, which only fires after a successful block, never after actually being hit.
        private void OnCreatureHit(Creature creature, CollisionInstance collisionInstance, EventTime eventTime)
        {
            if (!enableRetaliate || eventTime != EventTime.OnStart) return;
            if (creature == null || creature.isPlayer || creature.isKilled) return;
            if (!_trackedEnemies.Contains(creature)) return;
            if (creature.brain == null || creature.brain.isAttacking) return;
            if (Random.value >= _baseProfile.retaliateChance) return;

            BrainData brain = GetCachedBrain(creature);
            var melee = brain?.GetModule<BrainModuleMelee>(false);
            if (melee == null || melee.meleeIdle == null) return;

            creature.StartCoroutine(PerformRetaliate(creature, melee));
        }

        private IEnumerator PerformRetaliate(Creature creature, BrainModuleMelee melee)
        {
            yield return new WaitForSeconds(Random.Range(0.1f, 0.3f));
            if (creature != null && !creature.isKilled && creature.brain != null && !creature.brain.isAttacking)
            {
                melee.PlayRandomAttack();
                Debug.Log($"[HemaAI][Retaliate] '{creature.data?.name ?? creature.name}' countering through the hit");
            }
        }

        // Found via decompiling SharpAI (Nexus mod, personal-use analysis, logic reimplemented
        // natively here, not copied): reads the same per-hand incoming-threat data
        // (onHitCourse/distance/targetPointVelocity) that survived unchanged from that old mod's
        // codebase into the modern BrainModuleDetection.attackInfoLeft/Right. Deliberately gated
        // to only fire when the built-in automatic dodge is OFF (defense.dodgeEnabled == false,
        // e.g. our WorldClass tier relies on parry+sideDodge only) so this is a supplementary
        // safety net rather than a second decision system fighting the engine's own dodge logic.
        private void UpdateThreatDodge()
        {
            foreach (Creature e in _trackedEnemies)
            {
                if (e == null || e.isKilled || e.brain == null) continue;
                if (e.brain.isDodging || e.brain.isAttacking || e.brain.isDefending) continue;

                BrainData brain = GetCachedBrain(e);
                var defense = brain?.GetModule<BrainModuleDefense>(false);
                var detection = brain?.GetModule<BrainModuleDetection>(false);
                if (defense == null || detection == null || defense.dodgeEnabled) continue;

                bool leftThreat = detection.attackInfoLeft.onHitCourse && detection.attackInfoLeft.distance < 1.0f && detection.attackInfoLeft.targetPointVelocity.magnitude > 3.0f;
                bool rightThreat = detection.attackInfoRight.onHitCourse && detection.attackInfoRight.distance < 1.0f && detection.attackInfoRight.targetPointVelocity.magnitude > 3.0f;
                if (!leftThreat && !rightThreat) continue;

                if (_lastThreatDodgeTime.TryGetValue(e, out float lastTime) && Time.time - lastTime < 2.5f) continue;

                _lastThreatDodgeTime[e] = Time.time;
                defense.TriggerDodge(BrainModuleDefense.Dodge.Back);
                Debug.Log($"[HemaAI][ThreatDodge] '{e.data?.name ?? e.name}' stepping back from an incoming threat");
            }
        }

        private Creature FindClosestEnemy()
        {
            if (_playerTracker.Player == null) return null;
            Vector3 pos = _playerTracker.Player.transform.position;
            Creature closest = null;
            float closestDist = float.MaxValue;
            foreach (Creature e in _trackedEnemies)
            {
                if (e == null || e.isKilled) continue;
                float dist = Vector3.Distance(pos, e.transform.position);
                if (dist < closestDist) { closestDist = dist; closest = e; }
            }
            return closest;
        }
    }
}
