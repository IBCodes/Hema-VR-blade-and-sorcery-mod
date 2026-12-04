import json, os

# Run from the BasSDK folder, or set BAS_SDK to point at it
sdk = os.environ.get('BAS_SDK', os.path.dirname(os.path.abspath(__file__)))
base = f'{sdk}/BuildStaging/Catalogs/Mods/HemaAI'
os.makedirs(f'{base}/LootTables', exist_ok=True)
os.makedirs(f'{base}/Containers', exist_ok=True)
os.makedirs(f'{base}/Waves', exist_ok=True)

# Weapon loot tables
weapon_tables = {
    'WeaponHEMA_Longsword':    [('SwordLongCommon',3),('SwordLongReinforced',2),('SwordShortBastard',1)],
    'WeaponHEMA_Saber':        [('SwordSentaraSaber',3),('SwordSentaraCutlass',2),('ViennoiseSword',2),('SwordSentaraDuelingSword',1),('SwordOldieFalchion',1)],
    'WeaponHEMA_ArmingSword':  [('SwordShortLarge',3),('SwordShortCommon',2),('SwordShortAntique',1)],
    'WeaponHEMA_Greatsword':   [('SwordGreatCommon',3),('SwordGreatClaymore',2),('SwordGreatZweihander',1),('SwordGreatFine',1)],
    'WeaponHEMA_Spear':        [('SpearBladed',3),('SpearBoar',2),('SpearArrowhead',1)],
    'WeaponHEMA_Axe':          [('AxeShortWar',3),('AxeShortHorseman',2),('AxeShortCommon',1)],
    'WeaponHEMA_Buckler':      [('BucklerDuelist',3),('BucklerMetal',2),('BucklerWooden',1)],
    'WeaponHEMA_Shield':       [('ShieldRound',2),('ShieldPartisan',1)],
    'WeaponHEMA_Dagger':       [('DaggerFine',2),('DaggerCommon',2),('DaggerPierce',1)],
}

for tid, drops in weapon_tables.items():
    data = {
        "$type": "ThunderRoad.LootTable, ThunderRoad",
        "id": tid, "sensitiveContent": "None",
        "sensitiveFilterBehaviour": "Discard", "version": 1, "groupPath": "Weapons/HEMA",
        "levelledDrops": [{"$type": "ThunderRoad.LootTable+DropLevel, ThunderRoad", "dropLevel": 0,
            "drops": [{
                "$type": "ThunderRoad.LootTable+Drop, ThunderRoad",
                "mergeKey": f"h_{ref[:8].lower()}_{i:02d}",
                "referenceID": ref, "reference": "Item",
                "randMode": "ItemCount", "minMaxRand": {"x": 1.0, "y": 1.0},
                "probabilityWeight": float(w),
                "sensitiveContent": "None", "sensitiveFilterBehaviour": "Discard"
            } for i,(ref,w) in enumerate(drops)]
        }]
    }
    with open(f'{base}/LootTables/LootTable_{tid}.json', 'w') as f:
        json.dump(data, f, indent=2)
print(f"Created {len(weapon_tables)} loot tables")

# Helpers
def worn(ref_id, key):
    return {"$type":"ThunderRoad.ItemContent, ThunderRoad","quantity":1,
            "state":{"$type":"ThunderRoad.ContentStateWorn, ThunderRoad"},
            "customDataList":[],"mergeKey":f"h_{key}","referenceID":ref_id}

def held(table_id, holder, key):
    return {"$type":"ThunderRoad.TableContent, ThunderRoad","quantity":1,
            "state":{"$type":"ThunderRoad.ContentStateHolder, ThunderRoad","holderName":holder},
            "customDataList":[],"mergeKey":f"h_{key}","referenceID":table_id}

apparel = [
    worn("ApparelCivilianHandL","hl"), worn("ApparelCivilianHandR","hr"),
    worn("ApparelCivilianChest","chest"), worn("ApparelCivilianLegs","legs"),
    worn("ApparelCivilianBoots","boots"),
    {"$type":"ThunderRoad.TableContent, ThunderRoad","quantity":1,
     "state":{"$type":"ThunderRoad.ContentStateWorn, ThunderRoad"},
     "customDataList":[],"mergeKey":"h_hair","referenceID":"HairsSoldier"},
]

# Containers
containers = {
    'HemaFighter_Longsword':       ('Two-handed longsword',         [held('WeaponHEMA_Longsword','BackRight','main')]+apparel),
    'HemaFighter_Saber':           ('Saber',                        [held('WeaponHEMA_Saber','HipsRight','main')]+apparel),
    'HemaFighter_ArmingSwordBuckler': ('Arming sword and buckler',  [held('WeaponHEMA_ArmingSword','HipsRight','main'),held('WeaponHEMA_Buckler','HipsLeft','off')]+apparel),
    'HemaFighter_SaberBuckler':    ('Saber and buckler',            [held('WeaponHEMA_Saber','HipsRight','main'),held('WeaponHEMA_Buckler','HipsLeft','off')]+apparel),
    'HemaFighter_SwordShield':     ('Arming sword and round shield',[held('WeaponHEMA_ArmingSword','HipsRight','main'),held('WeaponHEMA_Shield','BackLeft','off')]+apparel),
    'HemaFighter_Greatsword':      ('Greatsword',                   [held('WeaponHEMA_Greatsword','BackRight','main')]+apparel),
    'HemaFighter_Spear':           ('Spear',                        [held('WeaponHEMA_Spear','BackRight','main')]+apparel),
    'HemaFighter_Axe':             ('Hand axe',                     [held('WeaponHEMA_Axe','HipsRight','main')]+apparel),
    'HemaFighter_Dagger':          ('Dagger',                       [held('WeaponHEMA_Dagger','HipsRight','main')]+apparel),
}

for cid, (desc, slots) in containers.items():
    data = {"$type":"ThunderRoad.ContainerData, ThunderRoad","id":cid,
            "sensitiveContent":"None","sensitiveFilterBehaviour":"Discard",
            "version":1,"groupPath":"Factions/HEMA",
            "displayName":desc,"description":desc,"containerContents":slots}
    with open(f'{base}/Containers/Container_{cid}.json', 'w') as f:
        json.dump(data, f, indent=2)
print(f"Created {len(containers)} containers")

# Waves
waves = [
    ('HEMA_Longsword',         '1Longsword',          'HemaFighter_Longsword',          1, 'Two-handed longsword duel. The core HEMA weapon.'),
    ('HEMA_Saber',             '2Saber',              'HemaFighter_Saber',              1, 'Saber duel. Test your cutting defence.'),
    ('HEMA_ArmingSwordBuckler','3Sword and Buckler',  'HemaFighter_ArmingSwordBuckler', 1, 'Arming sword and buckler - one-handed fencing.'),
    ('HEMA_SaberBuckler',      '4Saber and Buckler',  'HemaFighter_SaberBuckler',       1, 'Saber and buckler - aggressive cutting style.'),
    ('HEMA_SwordShield',       '5Sword and Shield',   'HemaFighter_SwordShield',        1, 'Arming sword and round shield - defensive style.'),
    ('HEMA_Greatsword',        '6Greatsword',         'HemaFighter_Greatsword',         1, 'Greatsword duel - long range, powerful.'),
    ('HEMA_Spear',             '7Spear',              'HemaFighter_Spear',              1, 'Spear duel - reach advantage, test your entry.'),
    ('HEMA_Axe',               '8Axe',                'HemaFighter_Axe',                1, 'Hand axe duel - hooking and chopping style.'),
    ('HEMA_Dagger',            '9Dagger',             'HemaFighter_Dagger',             1, 'Dagger duel - close range, very dangerous.'),
    ('HEMA_Group',             '10Group Fight',        'HemaFighter_Longsword',          3, 'Three longsword fighters. They take disciplined turns.'),
]

for wid, title, container_id, max_alive, desc in waves:
    data = {
        "$type":"ThunderRoad.WaveData, ThunderRoad","id":wid,
        "sensitiveContent":"None","sensitiveFilterBehaviour":"Discard",
        "version":2,"groupPath":"Sandbox","category":"9HEMA Sparring",
        "localizationId":wid,"title":title,"description":desc,
        "loopBehavior":"NoLoop","totalMaxAlive":max_alive,"alwaysAvailable":False,
        "waveSelectors":["Arena","Ruins","Market","Canyon","Citadel"],
        "factions":[{"$type":"ThunderRoad.WaveData+WaveFaction, ThunderRoad","factionID":3,"factionMaxAlive":max_alive}],
        "groups":[{
            "$type":"ThunderRoad.WaveData+Group, ThunderRoad",
            "mergeKey":f"{wid[:10]}_g01","reference":"Table",
            "referenceID":"HemaFighter_1200","overrideFaction":True,"factionID":3,
            "overrideContainer":True,"overrideContainerID":container_id,
            "overrideBrain":True,"overrideBrainID":"Hema_1200",
            "overrideMaxMelee":False,"overrideMaxMeleeCount":2,
            "groupHealthMultiplier":1.0,"minMaxCount":{"x":6,"y":6},
            "spawnPointIndex":-1,"prereqGroupIndex":-1,"prereqMaxRemainingAlive":0
        }],
        "modules":None
    }
    with open(f'{base}/Waves/Wave_{wid}.json', 'w') as f:
        json.dump(data, f, indent=2)

print(f"Created {len(waves)} waves")
print("\nSpawn book will show (under HEMA Sparring):")
for _,title,container_id,_,_ in waves:
    print(f"  {title}")
