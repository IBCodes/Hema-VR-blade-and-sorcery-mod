"""
HEMA AI Full Generator
Creates: 4 brain tiers, historically accurate containers, all HEMA weapon styles
"""
import json, os, shutil, glob

# Run from the BasSDK folder, or set BAS_SDK to point at it
SDK  = os.environ.get('BAS_SDK', os.path.dirname(os.path.abspath(__file__)))
BASE = f'{SDK}/BuildStaging/Catalogs/Default/bas/Brains'
OUT  = f'{SDK}/BuildStaging/Catalogs/Mods/HemaAI'

for d in ['Brains','LootTables','Containers','Waves']:
    os.makedirs(f'{OUT}/{d}', exist_ok=True)

# STEP 1: BRAIN TIERS
# Values interpolated from HemaRatingMapper.cs

def make_brain(rating_id, difficulty, values):
    """Patch Brain_HumanMedium.json with HEMA values."""
    with open(f'{BASE}/Brain_HumanMedium.json') as f:
        brain = json.load(f)
    brain['id'] = rating_id
    brain['groupPath'] = 'HEMA'
    brain['difficulty'] = difficulty

    for mod in brain['modules']:
        t = mod['$type']
        if 'BrainModuleMelee,' in t and 'Bow' not in t and 'Throw' not in t:
            for k,v in values.get('melee',{}).items(): mod[k] = v
        elif 'BrainModuleDefense,' in t:
            for k,v in values.get('defense',{}).items(): mod[k] = v
        elif 'BrainModuleHitReaction,' in t:
            for k,v in values.get('hitreaction',{}).items(): mod[k] = v
        elif 'BrainModuleMove,' in t:
            for k,v in values.get('move',{}).items(): mod[k] = v
        elif 'BrainModuleStance,' in t:
            for k,v in values.get('stance',{}).items(): mod[k] = v
        elif 'BrainModuleGrabbed,' in t:
            for k,v in values.get('grabbed',{}).items(): mod[k] = v
        elif 'BrainModuleEquipment,' in t:
            for k,v in values.get('equipment',{}).items(): mod[k] = v
        elif 'BrainModuleFear,' in t:
            for k,v in values.get('fear',{}).items(): mod[k] = v
        elif 'BrainModuleDetection,' in t:
            for k,v in values.get('detection',{}).items(): mod[k] = v

    with open(f'{OUT}/Brains/Brain_{rating_id}.json', 'w') as f:
        json.dump(brain, f, indent=2)
    print(f"  Brain_{rating_id}.json")

BRAIN_TIERS = {
    'Hema_650': {
        'difficulty': 3,
        'melee': {
            'minMaxTimeBetweenAttack': {'x':2.2,'y':4.0},
            'minAttackBehindChance': 0.03,
            'recoilNothingRiposteChance': {'x':0.40,'y':0.27},
            'recoilNothingRiposteModifier': {'x':0.10,'y':-0.06},
            'minMaxRiposteDelay': {'x':1.6,'y':2.7},
            'riposteSpeedAdditiveModifier': -0.10,
            'meleeSafeDistance': 4.0,
            'attackMaxAngle': 44.0,
            'attackTurnSpeedMultiplier': 1.05,
            'animationSpeedMultiplier': 0.95,
            'maxRangeDelta': 0.35,
            'weaponReachRatio': 0.68,
            'minimumWeaponMassMultiplier': 0.62,
            'minimumDamageToCancelAttack': 5.0,
            'damagedIgnoreDefenseWindow': 0.72,
            'meleeMax': 3,
        },
        'defense': {
            'aboutToBeHitTiming': 0.66,
            'riposteBlockRequirement': 0.70,
            'parryAdjustSpeed': 4.5,
            'dangerLevelDecreaseTime': 0.43,
            'shieldRiposteChance': 0.20,
            'dodgeEnabled': True,
            'sideDodgeEnabled': True,
            'turnSpeedRatio': 1.06,
            'dodgeWhenGrabbed': False,
            'dodgeWhenWeaponGrabbed': False,
        },
        'hitreaction': {'recoverySpeed': 0.80, 'parryRecoilCooldown': 1.15},
        'detection': {'minMaxTouchReactDelay': {'x':0.18,'y':0.48}},
        'move': {
            'runDistance': 3.4, 'tooCloseDistance': 0.52,
            'strafeMinDelay': 2.1, 'strafeMaxDelay': 6.2,
            'locomotionOverride': True,
            'locomotionBackwardSpeedMultiplier': 0.62,
            'locomotionStrafeSpeedMultiplier': 0.73,
        },
        'stance': {'minMaxTimeBetweenChangeSubStance': {'x':3.1,'y':8.2}},
        'grabbed': {'freeOneHandDelay': 2.3, 'freeBothHandDelay': 5.7, 'grabThrowMinVelocity': 1.88},
        'equipment': {'allowArmGrabDisarm': True, 'grabDisarmPushLevel': 1},
        'fear': {'receiving': True, 'cowerDuration': 9.2},
    },
    'Hema_1200': {  # regenerate with all fields
        'difficulty': 3,
        'melee': {
            'minMaxTimeBetweenAttack': {'x':1.2,'y':2.5},
            'minAttackBehindChance': 0.08,
            'recoilNothingRiposteChance': {'x':0.20,'y':0.50},
            'recoilNothingRiposteModifier': {'x':0.05,'y':-0.03},
            'minMaxRiposteDelay': {'x':0.8,'y':1.5},
            'riposteSpeedAdditiveModifier': -0.02,
            'meleeSafeDistance': 3.5,
            'attackMaxAngle': 35.0,
            'attackTurnSpeedMultiplier': 0.8,
            'animationSpeedMultiplier': 1.02,
            'maxRangeDelta': 0.22,
            'weaponReachRatio': 0.78,
            'minimumWeaponMassMultiplier': 0.70,
            'minimumDamageToCancelAttack': 8.0,
            'damagedIgnoreDefenseWindow': 0.45,
            'meleeMax': 2,
        },
        'defense': {
            'aboutToBeHitTiming': 0.50,
            'riposteBlockRequirement': 0.50,
            'parryAdjustSpeed': 6.0,
            'dangerLevelDecreaseTime': 0.60,
            'shieldRiposteChance': 0.35,
            'dodgeEnabled': True,
            'sideDodgeEnabled': True,
            'turnSpeedRatio': 0.90,
            'dodgeWhenGrabbed': True,
            'dodgeWhenWeaponGrabbed': True,
        },
        'hitreaction': {'recoverySpeed': 1.0, 'parryRecoilCooldown': 1.5},
        'detection': {'minMaxTouchReactDelay': {'x':0.05,'y':0.15}},
        'move': {
            'runDistance': 2.8, 'tooCloseDistance': 0.65,
            'strafeMinDelay': 1.0, 'strafeMaxDelay': 4.0,
            'locomotionOverride': True,
            'locomotionBackwardSpeedMultiplier': 0.80,
            'locomotionStrafeSpeedMultiplier': 0.90,
        },
        'stance': {'minMaxTimeBetweenChangeSubStance': {'x':5.0,'y':12.0}},
        'grabbed': {'freeOneHandDelay': 1.5, 'freeBothHandDelay': 4.0, 'grabThrowMinVelocity': 2.5},
        'equipment': {'allowArmGrabDisarm': True, 'grabDisarmPushLevel': 2},
        'fear': {'receiving': True, 'cowerDuration': 5.0},
    },
    'Hema_1600': {
        'difficulty': 3,
        'melee': {
            'minMaxTimeBetweenAttack': {'x':0.84,'y':1.90},
            'minAttackBehindChance': 0.20,
            'recoilNothingRiposteChance': {'x':0.13,'y':0.66},
            'recoilNothingRiposteModifier': {'x':0.03,'y':-0.02},
            'minMaxRiposteDelay': {'x':0.54,'y':1.06},
            'riposteSpeedAdditiveModifier': 0.01,
            'meleeSafeDistance': 3.2,
            'attackMaxAngle': 29.0,
            'attackTurnSpeedMultiplier': 0.68,
            'animationSpeedMultiplier': 1.06,
            'maxRangeDelta': 0.16,
            'weaponReachRatio': 0.84,
            'minimumWeaponMassMultiplier': 0.76,
            'minimumDamageToCancelAttack': 11.0,
            'damagedIgnoreDefenseWindow': 0.33,
            'meleeMax': 1,
        },
        'defense': {
            'aboutToBeHitTiming': 0.41,
            'riposteBlockRequirement': 0.39,
            'parryAdjustSpeed': 7.6,
            'dangerLevelDecreaseTime': 0.76,
            'shieldRiposteChance': 0.52,
            'dodgeEnabled': True,
            'sideDodgeEnabled': True,
            'turnSpeedRatio': 0.82,
            'dodgeWhenGrabbed': True,
            'dodgeWhenWeaponGrabbed': True,
        },
        'hitreaction': {'recoverySpeed': 1.32, 'parryRecoilCooldown': 1.78},
        'detection': {'minMaxTouchReactDelay': {'x':0.01,'y':0.07}},
        'move': {
            'runDistance': 2.48, 'tooCloseDistance': 0.74,
            'strafeMinDelay': 0.4, 'strafeMaxDelay': 2.6,
            'locomotionOverride': True,
            'locomotionBackwardSpeedMultiplier': 0.92,
            'locomotionStrafeSpeedMultiplier': 0.96,
        },
        'stance': {'minMaxTimeBetweenChangeSubStance': {'x':6.6,'y':15.2}},
        'grabbed': {'freeOneHandDelay': 1.0, 'freeBothHandDelay': 2.8, 'grabThrowMinVelocity': 3.2},
        'equipment': {'allowArmGrabDisarm': False, 'grabDisarmPushLevel': 3},
        'fear': {'receiving': False, 'cowerDuration': 0.0},
    },
    'Hema_2000': {
        'difficulty': 3,
        'melee': {
            'minMaxTimeBetweenAttack': {'x':0.48,'y':1.30},
            'minAttackBehindChance': 0.40,
            'recoilNothingRiposteChance': {'x':0.056,'y':0.82},
            'recoilNothingRiposteModifier': {'x':0.01,'y':-0.01},
            'minMaxRiposteDelay': {'x':0.28,'y':0.62},
            'riposteSpeedAdditiveModifier': 0.04,
            'meleeSafeDistance': 3.08,
            'attackMaxAngle': 23.0,
            'attackTurnSpeedMultiplier': 0.56,
            'animationSpeedMultiplier': 1.10,
            'maxRangeDelta': 0.10,
            'weaponReachRatio': 0.90,
            'minimumWeaponMassMultiplier': 0.82,
            'minimumDamageToCancelAttack': 14.0,
            'damagedIgnoreDefenseWindow': 0.21,
            'meleeMax': 1,
        },
        'defense': {
            'aboutToBeHitTiming': 0.324,
            'riposteBlockRequirement': 0.276,
            'parryAdjustSpeed': 9.2,
            'dangerLevelDecreaseTime': 0.92,
            'shieldRiposteChance': 0.64,
            'dodgeEnabled': False,
            'sideDodgeEnabled': True,
            'turnSpeedRatio': 0.74,
            'dodgeWhenGrabbed': True,
            'dodgeWhenWeaponGrabbed': True,
        },
        'hitreaction': {'recoverySpeed': 1.64, 'parryRecoilCooldown': 2.06},
        'detection': {'minMaxTouchReactDelay': {'x':0.0,'y':0.02}},
        'move': {
            'runDistance': 2.28, 'tooCloseDistance': 0.82,
            'strafeMinDelay': 0.0, 'strafeMaxDelay': 1.76,
            'locomotionOverride': True,
            'locomotionBackwardSpeedMultiplier': 0.98,
            'locomotionStrafeSpeedMultiplier': 0.99,
        },
        'stance': {'minMaxTimeBetweenChangeSubStance': {'x':7.8,'y':18.4}},
        'grabbed': {'freeOneHandDelay': 0.6, 'freeBothHandDelay': 1.8, 'grabThrowMinVelocity': 3.8},
        'equipment': {'allowArmGrabDisarm': False, 'grabDisarmPushLevel': 4},
        'fear': {'receiving': False, 'cowerDuration': 0.0},
    },
}

print("=== Generating Brain JSONs ===")
for brain_id, cfg in BRAIN_TIERS.items():
    make_brain(brain_id, cfg['difficulty'], cfg)

# STEP 2: WEAPON LOOT TABLES
print("\n=== Generating Loot Tables ===")

def make_table(tid, drops):
    data = {
        "$type": "ThunderRoad.LootTable, ThunderRoad",
        "id": tid, "sensitiveContent": "None",
        "sensitiveFilterBehaviour": "Discard", "version": 1, "groupPath": "Weapons/HEMA",
        "levelledDrops": [{"$type": "ThunderRoad.LootTable+DropLevel, ThunderRoad", "dropLevel": 0,
            "drops": [{"$type": "ThunderRoad.LootTable+Drop, ThunderRoad",
                "mergeKey": f"h_{ref[:8].lower()}_{i:02d}",
                "referenceID": ref, "reference": "Item",
                "randMode": "ItemCount", "minMaxRand": {"x":1.0,"y":1.0},
                "probabilityWeight": float(w),
                "sensitiveContent": "None", "sensitiveFilterBehaviour": "Discard"
            } for i,(ref,w) in enumerate(drops)]
        }]
    }
    with open(f'{OUT}/LootTables/LootTable_{tid}.json', 'w') as f:
        json.dump(data, f, indent=2)

WEAPON_TABLES = {
    'HEMA_Longsword':        [('SwordLongCommon',3),('SwordLongReinforced',2),('SwordShortBastard',1)],
    'HEMA_Saber':            [('SwordSentaraSaber',3),('SwordSentaraCutlass',2),('ViennoiseSword',2),('SwordOldieFalchion',1)],
    'HEMA_Rapier':           [('Rapier',3),('SwordSentaraDuelingSword',1)],
    'HEMA_Smallsword':       [('SwordSentaraDuelingSword',3),('Rapier',1)],
    'HEMA_ArmingSword':      [('SwordShortLarge',3),('SwordShortCommon',2),('SwordShortAntique',1)],
    'HEMA_Messer':           [('SwordOldieFalchion',3),('SwordShortBastard',2)],
    'HEMA_Greatsword':       [('SwordGreatCommon',3),('SwordGreatClaymore',2),('SwordGreatZweihander',1),('SwordGreatFine',1)],
    'HEMA_Poleaxe':          [('AxeLongHalberd',3),('AxeLongBardiche',1)],
    'HEMA_Spear':            [('SpearBladed',3),('SpearBoar',2),('SpearArrowhead',1)],
    'HEMA_Staff':            [('StaffScholar',3),('StaffMaster',1)],
    'HEMA_Dagger':           [('DaggerFine',2),('DaggerCommon',2),('DaggerPierce',1)],
    'HEMA_Axe':              [('AxeShortWar',3),('AxeShortHorseman',2),('AxeShortCommon',1)],
    'HEMA_Buckler':          [('BucklerDuelist',3),('BucklerMetal',2),('BucklerWooden',1)],
    'HEMA_ShieldRound':      [('ShieldRound',2),('ShieldPartisan',1)],
}

for tid, drops in WEAPON_TABLES.items():
    make_table(tid, drops)
    print(f"  LootTable_{tid}")

# STEP 3: APPAREL TIER DEFINITIONS
# Historical accuracy by weapon tradition

def worn(ref, key):
    return {"$type":"ThunderRoad.ItemContent, ThunderRoad","quantity":1,
            "state":{"$type":"ThunderRoad.ContentStateWorn, ThunderRoad"},
            "customDataList":[],"mergeKey":f"h_{key}","referenceID":ref}

def held(table, holder, key):
    return {"$type":"ThunderRoad.TableContent, ThunderRoad","quantity":1,
            "state":{"$type":"ThunderRoad.ContentStateHolder, ThunderRoad","holderName":holder},
            "customDataList":[],"mergeKey":f"h_{key}","referenceID":table}

hair = {"$type":"ThunderRoad.TableContent, ThunderRoad","quantity":1,
        "state":{"$type":"ThunderRoad.ContentStateWorn, ThunderRoad"},
        "customDataList":[],"mergeKey":"h_hair","referenceID":"HairsSoldier"}

# Civilian - base training clothes, no armour
CIVILIAN = [
    worn("ApparelCivilianHandL","hl"), worn("ApparelCivilianHandR","hr"),
    worn("ApparelCivilianChest","chest"), worn("ApparelCivilianLegs","legs"),
    worn("ApparelCivilianBoots","boots"), hair,
]

# Light leather - padded doublet, no helmet (improvisational training armour)
LIGHT_LEATHER = [
    worn("ApparelImprovisedLeatherWristL","wl"), worn("ApparelImprovisedLeatherWristR","wr"),
    worn("ApparelImprovisedLeatherTorso","torso"),
    worn("ApparelImprovisedLeatherShoulders","sho"),
    worn("ApparelImprovisedPants","pants"),
    worn("ApparelImprovisedLeatherFeet","feet"), hair,
]

# Mercenary - light fighter jacket, no helmet (cavalry/civilian combat)
MERCENARY = [
    worn("ApparelMercenaryHand1L","ml"), worn("ApparelMercenaryHand1R","mr"),
    worn("ApparelMercenaryJacket","jacket"),
    worn("ApparelMercenaryPants","pants"),
    worn("ApparelMercenaryBoots","boots"), hair,
]

# Mercenary Heavy - full mercenary kit with shoulders
MERCENARY_HEAVY = [
    worn("ApparelMercenaryHand1L","ml"), worn("ApparelMercenaryHand1R","mr"),
    worn("ApparelMercenaryJacket","jacket"),
    worn("ApparelMercenaryShoulderL1","sl"), worn("ApparelMercenaryShoulderR1","sr"),
    worn("ApparelMercenaryPants","pants"),
    worn("ApparelMercenaryBoots","boots"),
    worn("ApparelMercenaryHeadband","hb"), hair,
]

# Rogue - light leather doublet (court fencing, rapier style)
ROGUE = [
    worn("ApparelRogueHandL","rl"), worn("ApparelRogueHandR","rr"),
    worn("ApparelRoguePants","pants"),
    worn("ApparelRogueBoots","boots"), hair,
]

# Rogue Heavy - with shoulders and chest protection
ROGUE_HEAVY = [
    worn("ApparelRogueHandL","rl"), worn("ApparelRogueHandR","rr"),
    worn("ApparelRogueChestplate","chest"),
    worn("ApparelRogueShoulders","sho"),
    worn("ApparelRoguePants","pants"),
    worn("ApparelRogueBoots","boots"),
    worn("ApparelRogueHelmet","helm"), hair,
]

# Bandit - rough warrior (open helmet, light jacket)
BANDIT = [
    worn("ApparelBanditGloveL","bl"), worn("ApparelBanditGloveR","br"),
    worn("ApparelBanditJacket","jacket"),
    worn("ApparelBanditPants","pants"),
    worn("ApparelBanditBoots","boots"),
    worn("ApparelBanditHelmet","helm"), hair,
]

# Soldier - partial plate (tournament ready, 15th century)
SOLDIER = [
    worn("ApparelSoldierGloveL","sl"), worn("ApparelSoldierGloveR","sr"),
    worn("ApparelSoldierJacket","jacket"),
    worn("ApparelSoldierShoulderL","shl"), worn("ApparelSoldierShoulderR","shr"),
    worn("ApparelSoldierPants","pants"),
    worn("ApparelSoldierBoots","boots"),
    worn("ApparelSoldierHelmet","helm"), hair,
]

# Officer/Full Plate - master of arms, full harness
OFFICER = [
    worn("ApparelOfficerHandL","ol"), worn("ApparelOfficerHandR","or"),
    worn("ApparelOfficerChest","chest"),
    worn("ApparelOfficerShoulder1L","sl"), worn("ApparelOfficerShoulder1R","sr"),
    worn("ApparelOfficerLegs","legs"),
    worn("ApparelOfficerBoots","boots"),
    worn("ApparelOfficerHelmet","helm"), hair,
]

# Druid/Monk - staff tradition, no armour
DRUID = [
    worn("ApparelDruidHandL","dl"), worn("ApparelDruidHandR","dr"),
    worn("ApparelDruidTorso","torso"),
    worn("ApparelDruidLegs","legs"),
    worn("ApparelDruidFeet","feet"),
    worn("ApparelDruidHeadband","hb"), hair,
]

# STEP 4: WEAPON STYLE DEFINITIONS
# Each style: (weapon_table, holder, offhand_table, offhand_holder, description, apparel_tiers)
# apparel_tiers = (650, 1200, 1600, 2000)

# Styles: (weapon_table, main_holder, offhand_table_or_None, off_holder, description, [apparel per tier])
STYLES = {
    # LONGSWORD (German/Italian tradition, full armour progression)
    'Longsword': (
        'HEMA_Longsword', 'BackRight', None, None,
        'Two-handed longsword. Core of the German and Italian HEMA traditions.',
        [CIVILIAN, LIGHT_LEATHER, SOLDIER, OFFICER]
    ),
    # SABER (Eastern European cavalry/civilian - NO ARMOUR, speed is defence)
    'Saber': (
        'HEMA_Saber', 'HipsRight', None, None,
        'Cutting sword or saber. Speed and cutting technique - historically unarmoured.',
        [CIVILIAN, MERCENARY, MERCENARY, MERCENARY_HEAVY]
    ),
    # RAPIER (Italian/Spanish court duelling - light clothes)
    'Rapier': (
        'HEMA_Rapier', 'HipsRight', None, None,
        'Rapier. Italian and Spanish thrust-focused court fencing style.',
        [CIVILIAN, ROGUE, ROGUE, ROGUE_HEAVY]
    ),
    # RAPIER + DAGGER (main gauche, dual-wield fencing)
    'Rapier_Dagger': (
        'HEMA_Rapier', 'HipsRight', 'HEMA_Dagger', 'HipsLeft',
        'Rapier and dagger (main gauche). Italian dual-wield system.',
        [CIVILIAN, ROGUE, ROGUE, ROGUE_HEAVY]
    ),
    # SMALLSWORD (18th century court weapon, thrust-dominant)
    'Smallsword': (
        'HEMA_Smallsword', 'HipsRight', None, None,
        'Smallsword. Eighteenth-century thrust-focused court and duelling weapon.',
        [CIVILIAN, MERCENARY, ROGUE, ROGUE_HEAVY]
    ),
    # ARMING SWORD + BUCKLER (13th-14th century civilian)
    'ArmingSword_Buckler': (
        'HEMA_ArmingSword', 'HipsRight', 'HEMA_Buckler', 'HipsLeft',
        'Arming sword and buckler. I.33 and Fiore tradition.',
        [CIVILIAN, LIGHT_LEATHER, BANDIT, SOLDIER]
    ),
    # ARMING SWORD + ROUND SHIELD (Norse/medieval knight)
    'Sword_Shield': (
        'HEMA_ArmingSword', 'HipsRight', 'HEMA_ShieldRound', 'BackLeft',
        'Sword and round shield. Norse and medieval knight tradition.',
        [CIVILIAN, LIGHT_LEATHER, SOLDIER, OFFICER]
    ),
    # GREATSWORD / ZWEIHANDER (16th century Landsknecht)
    # Historically: flashy mercenary clothes, NOT full plate - they needed mobility
    'Greatsword': (
        'HEMA_Greatsword', 'BackRight', None, None,
        'Greatsword or Zweihander. Landsknecht Dopplsoldner tradition.',
        [CIVILIAN, BANDIT, MERCENARY_HEAVY, MERCENARY_HEAVY]
    ),
    # MESSER (German single-edge longsword, civilian/mercenary)
    'Messer': (
        'HEMA_Messer', 'HipsRight', None, None,
        'Messer or falchion. German single-edge sword tradition.',
        [CIVILIAN, BANDIT, MERCENARY, SOLDIER]
    ),
    # POLEAXE / HALBERD (15th century tournament - FULL PLATE)
    'Poleaxe': (
        'HEMA_Poleaxe', 'BackRight', None, None,
        'Poleaxe or halberd. Tournament weapon - historically used in full plate armour.',
        [CIVILIAN, SOLDIER, SOLDIER, OFFICER]
    ),
    # SPEAR (ancient through medieval - armoured progression)
    'Spear': (
        'HEMA_Spear', 'BackRight', None, None,
        'Spear. Test your entry and range management against a reach weapon.',
        [CIVILIAN, LIGHT_LEATHER, SOLDIER, OFFICER]
    ),
    # STAFF / QUARTERSTAFF (English and monastic tradition - no armour)
    'Staff': (
        'HEMA_Staff', 'BackRight', None, None,
        'Quarterstaff. English and monastic tradition - no armour, pure technique.',
        [CIVILIAN, DRUID, DRUID, DRUID]
    ),
    # DAGGER (close-quarter grappling systems - no armour)
    'Dagger': (
        'HEMA_Dagger', 'HipsRight', None, None,
        'Dagger. Close-quarter fighting - speed and nerve, not armour.',
        [CIVILIAN, ROGUE, ROGUE, ROGUE_HEAVY]
    ),
    # AXE (Norse/Viking tradition)
    'Axe': (
        'HEMA_Axe', 'HipsRight', None, None,
        'Hand axe. Norse and Viking tradition.',
        [CIVILIAN, LIGHT_LEATHER, BANDIT, SOLDIER]
    ),
}

# STEP 5: GENERATE CONTAINERS AND WAVES
# One wave + one container per weapon style, not one per rating tier. Difficulty
# is controlled live by the "HEMA Rating" slider in Mod Options: HemaEnemyModifier.Apply
# overwrites the spawned creature's BrainData fields to match the CURRENT slider value
# every time a creature is detected (HemaAIMod.HandleNewCreature), regardless of which
# brain tier the wave assigned at spawn time - so the old 4-waves-per-weapon split was
# already redundant for behavior, it only changed the starting apparel. Using the
# Club Fighter (1200) tier's apparel/brain as the fixed baseline look, since 1200 is
# also HemaAIMod.hemaRating's own default value.
print("\n=== Generating Containers and Waves ===")

BASELINE_RATING = 1200
BASELINE_LABEL = 'Club Fighter'
BASELINE_BRAIN = 'Hema_1200'
BASELINE_APPAREL_INDEX = 1  # index into each style's apparel_tiers list

# Style order determines wave title prefix (groups related weapons together)
STYLE_ORDER = [
    'Longsword', 'Saber', 'Rapier', 'Rapier_Dagger', 'Smallsword',
    'ArmingSword_Buckler', 'Sword_Shield', 'Greatsword', 'Messer',
    'Poleaxe', 'Spear', 'Staff', 'Dagger', 'Axe',
]

waves_created = 0
containers_created = 0

for style_idx, style_name in enumerate(STYLE_ORDER):
    weapon_table, main_holder, off_table, off_holder, desc, apparel_tiers = STYLES[style_name]
    apparel = apparel_tiers[BASELINE_APPAREL_INDEX]
    container_id = f'HemaFighter_{style_name}'
    title_num = f'{style_idx + 1:02d}'

    # Build container slots
    slots = []
    if off_table:
        slots.append(held(weapon_table, main_holder, 'main'))
        slots.append(held(off_table, off_holder, 'off'))
    else:
        slots.append(held(weapon_table, main_holder, 'main'))
    slots.extend(apparel)

    # Container JSON
    container_data = {
        "$type": "ThunderRoad.ContainerData, ThunderRoad",
        "id": container_id, "sensitiveContent": "None",
        "sensitiveFilterBehaviour": "Discard", "version": 1,
        "groupPath": "Factions/HEMA",
        "displayName": style_name.replace('_', ' '),
        "description": desc, "containerContents": slots
    }
    with open(f'{OUT}/Containers/Container_{container_id}.json', 'w') as f:
        json.dump(container_data, f, indent=2)
    containers_created += 1

    # Wave JSON
    style_display = style_name.replace('_', ' + ')
    wave_id = f'HEMA_{style_name}'
    wave_data = {
        "$type": "ThunderRoad.WaveData, ThunderRoad",
        "id": wave_id, "sensitiveContent": "None",
        "sensitiveFilterBehaviour": "Discard", "version": 2,
        "groupPath": "Sandbox", "category": "9HEMA Sparring",
        "localizationId": wave_id,
        "title": f"{title_num}{style_display}",
        "description": f"{desc} Difficulty is set live by the \"HEMA Rating\" slider in this mod's Options menu.",
        "loopBehavior": "NoLoop", "totalMaxAlive": 1,
        "alwaysAvailable": False,
        "waveSelectors": ["Arena","Ruins","Market","Canyon","Citadel"],
        "factions": [{"$type":"ThunderRoad.WaveData+WaveFaction, ThunderRoad","factionID":3,"factionMaxAlive":1}],
        "groups": [{
            "$type": "ThunderRoad.WaveData+Group, ThunderRoad",
            "mergeKey": f"{wave_id[:12]}_g01",
            "reference": "Table", "referenceID": "HemaFighter_1200",
            "overrideFaction": True, "factionID": 3,
            "overrideContainer": True, "overrideContainerID": container_id,
            "overrideBrain": True, "overrideBrainID": BASELINE_BRAIN,
            "overrideMaxMelee": False, "overrideMaxMeleeCount": 1,
            "groupHealthMultiplier": 1.0, "minMaxCount": {"x":6,"y":6},
            "spawnPointIndex": -1, "prereqGroupIndex": -1, "prereqMaxRemainingAlive": 0
        }],
        "modules": None
    }
    with open(f'{OUT}/Waves/Wave_{wave_id}.json', 'w') as f:
        json.dump(wave_data, f, indent=2)
    waves_created += 1

# Group fight wave (3v1, longsword) - difficulty likewise set live by the slider
group_wave = {
    "$type": "ThunderRoad.WaveData, ThunderRoad",
    "id": "HEMA_GroupFight",
    "sensitiveContent": "None", "sensitiveFilterBehaviour": "Discard",
    "version": 2, "groupPath": "Sandbox", "category": "9HEMA Sparring",
    "localizationId": "HEMA_GroupFight",
    "title": "99Group Fight",
    "description": "Three longsword fighters. They take disciplined turns - only one attacks at a time. Difficulty is set live by the \"HEMA Rating\" slider in this mod's Options menu.",
    "loopBehavior": "NoLoop", "totalMaxAlive": 3, "alwaysAvailable": False,
    "waveSelectors": ["Arena","Ruins","Market","Canyon","Citadel"],
    "factions": [{"$type":"ThunderRoad.WaveData+WaveFaction, ThunderRoad","factionID":3,"factionMaxAlive":3}],
    "groups": [{
        "$type": "ThunderRoad.WaveData+Group, ThunderRoad",
        "mergeKey": "hema_grp_g01", "reference": "Table",
        "referenceID": "HemaFighter_1200", "overrideFaction": True, "factionID": 3,
        "overrideContainer": True, "overrideContainerID": "HemaFighter_Longsword",
        "overrideBrain": True, "overrideBrainID": BASELINE_BRAIN,
        "overrideMaxMelee": False, "overrideMaxMeleeCount": 2,
        "groupHealthMultiplier": 1.0, "minMaxCount": {"x":6,"y":6},
        "spawnPointIndex": -1, "prereqGroupIndex": -1, "prereqMaxRemainingAlive": 0
    }],
    "modules": None
}
with open(f'{OUT}/Waves/Wave_HEMA_GroupFight.json', 'w') as f:
    json.dump(group_wave, f, indent=2)
waves_created += 1

print(f"  {containers_created} containers created")
print(f"  {waves_created} waves created")
print(f"\n=== DONE ===")
print(f"Spawn book will show {waves_created} entries under 'HEMA Sparring' - one per weapon style")
print(f"  Weapon styles: {len(STYLE_ORDER)}")
print(f"  Difficulty is no longer picked at spawn time - use the \"HEMA Rating\" slider in Mod Options")
