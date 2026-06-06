import os
import json
from flask import Flask, jsonify, request, render_template

app = Flask(__name__)

CONFIG_DIR = os.path.normpath(
    os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Resources', 'Configs')
)

WEAPON_DEFAULTS = {
    'isBeam': False,
    'damage': 1,
    'projectileResource': 'Projectiles/SimpleProjectile',
    'fireRpm': 400,
    'projectileSpeed': 40,
    'range': 120,
    'heatLimit': 200,
    'heatCooldownRate': 60,
    'autoFire': False,
    'spreadAngle': 7,
    'alternatingFire': True,
    'alternationDelay': 0.1,
    'homing': False,
}

SHIP_DEFAULTS = {
    'prefabPath': '',
    'inputControlled': False,
    'health': 100,
    'viewRange': 100,
    'viewAllRange': 15,
    'viewAngle': 90,
    'eventLabels': {'type': '', 'size': '', 'upgradeResource': ''},
    'weaponConfPath': '',
    'mass': 300,
    'maxSpeed': 12,
    'acceleration': 1,
    'deceleration': 2,
    'rotationSpeed': 2,
    'lateralDriftCompensation': 0.6,
    'drag': 1,
    'tiltAmount': 1.5,
    'maxTiltAngle': 30,
    'useAvoidance': True,
    'navRadius': 3,
    'reduceSpeed': False,
    'aiGraphPath': '',
    'aiSpotRange': 50,
    'aiSpotProjection': 0.2,
    'aiLoseRange': 100,
    'aiAttackRange': 30,
    'sonarWaves': True,
    'sonarWaveResource': 'UIs/SonarWave',
    'sonarWavesInterval': 5,
    'sonarWavesJitter': 3,
    'sonarWaveRadius': 17,
    'sonarWaveDuration': 1.2,
    'sonarWaveHideDelay': 3,
    'sonarWaveWidth': 3,
    'useWavePush': True,
    'shockPushDistance': 8,
    'shockPushVelo': 10.5,
    'loot': None,
}


def read_json(filename):
    path = os.path.join(CONFIG_DIR, filename)
    with open(path, 'r', encoding='utf-8') as f:
        return json.load(f)


def write_json(filename, data):
    path = os.path.join(CONFIG_DIR, filename)
    with open(path, 'w', encoding='utf-8') as f:
        json.dump(data, f, indent=2, ensure_ascii=False)
        f.write('\n')


def list_configs(prefix):
    result = []
    for fname in sorted(os.listdir(CONFIG_DIR)):
        if fname.startswith(prefix) and fname.endswith('.json') and not fname.endswith('.meta'):
            result.append(fname)
    return result


def merge_with_defaults(data, defaults):
    result = defaults.copy()
    result.update(data)
    return result


def compute_weapon_derived(data):
    is_beam = data.get('isBeam', False)
    damage = data.get('damage', 0)
    fire_rpm = data.get('fireRpm', 0)
    projectile_speed = data.get('projectileSpeed', 0)

    if is_beam:
        dps = float(damage)
    else:
        dps = float(damage * fire_rpm / 60.0) if fire_rpm else 0

    ttk = 100.0 / dps if dps > 0 else float('inf')
    heat_limit = data.get('heatLimit', 0)
    heat_cool = data.get('heatCooldownRate', 1)
    overheat_time = heat_limit / heat_cool if heat_cool and heat_limit else 0
    burst_damage = dps * overheat_time if overheat_time else 0
    effective_range = data.get('range', 0)
    bullet_travel_time = effective_range / projectile_speed if projectile_speed else 0

    return {
        'dps': round(dps, 2),
        'ttk100': round(ttk, 2) if ttk != float('inf') else None,
        'overheatTime': round(overheat_time, 2) if overheat_time else None,
        'burstDamage': round(burst_damage, 0),
        'travelTime': round(bullet_travel_time, 2),
    }


def compute_ship_derived(data, weapons_map):
    accel_time = '—'
    if data.get('maxSpeed') and data.get('acceleration'):
        accel_time = round(data['maxSpeed'] / data['acceleration'], 2)

    agility = '—'
    if data.get('rotationSpeed') and data.get('maxSpeed'):
        agility = round(data['rotationSpeed'] * data['maxSpeed'], 2)

    weapon_dps = '—'
    weapon_name = data.get('weaponConfPath', '')
    if weapon_name and weapon_name in weapons_map:
        weapon_dps = weapons_map[weapon_name]

    combat_power = '—'
    if isinstance(weapon_dps, (int, float)) and data.get('health'):
        combat_power = round(data['health'] * weapon_dps, 0)

    ehp = data.get('health', 0)

    return {
        'weaponDps': weapon_dps,
        'accelTime': accel_time,
        'agility': agility,
        'combatPower': combat_power,
        'ehp': ehp,
    }


@app.route('/')
def index():
    return render_template('index.html')


@app.route('/api/weapons')
def get_weapons():
    weapons = []
    for fname in list_configs('weapon_'):
        name = fname.replace('.json', '')
        data = read_json(fname)
        data = merge_with_defaults(data, WEAPON_DEFAULTS)
        derived = compute_weapon_derived(data)
        weapons.append({'name': name, 'data': data, 'derived': derived})
    return jsonify(weapons)


@app.route('/api/ships')
def get_ships():
    weapons_map = {}
    for fname in list_configs('weapon_'):
        wname = fname.replace('.json', '')
        wdata = read_json(fname)
        wdata = merge_with_defaults(wdata, WEAPON_DEFAULTS)
        wderived = compute_weapon_derived(wdata)
        weapons_map[wname] = wderived['dps']

    ships = []
    for fname in list_configs('ship_'):
        name = fname.replace('.json', '')
        data = read_json(fname)
        data = merge_with_defaults(data, SHIP_DEFAULTS)
        derived = compute_ship_derived(data, weapons_map)
        ships.append({'name': name, 'data': data, 'derived': derived})
    return jsonify(ships)


@app.route('/api/loot')
def get_loot():
    return jsonify(read_json('loots.json'))


@app.route('/api/upgrades')
def get_upgrades():
    return jsonify(read_json('upgrades.json'))


@app.route('/api/weapons/<name>', methods=['PUT'])
def update_weapon(name):
    data = request.get_json()
    filename = f'{name}.json'
    del data['name']
    write_json(filename, data)
    saved = read_json(filename)
    saved = merge_with_defaults(saved, WEAPON_DEFAULTS)
    derived = compute_weapon_derived(saved)
    return jsonify({'name': name, 'data': saved, 'derived': derived})


@app.route('/api/weapons', methods=['POST'])
def create_weapon():
    data = request.get_json()
    name = data.pop('name', None)
    if not name:
        return jsonify({'error': 'name is required'}), 400
    filename = f'{name}.json'
    if os.path.exists(os.path.join(CONFIG_DIR, filename)):
        return jsonify({'error': f'Weapon {name} already exists'}), 409
    data = merge_with_defaults(data, WEAPON_DEFAULTS)
    write_json(filename, data)
    saved = read_json(filename)
    saved = merge_with_defaults(saved, WEAPON_DEFAULTS)
    derived = compute_weapon_derived(saved)
    return jsonify({'name': name, 'data': saved, 'derived': derived}), 201


@app.route('/api/weapons/<name>', methods=['DELETE'])
def delete_weapon(name):
    filename = f'{name}.json'
    path = os.path.join(CONFIG_DIR, filename)
    if os.path.exists(path):
        os.remove(path)
        return jsonify({'success': True})
    return jsonify({'error': 'Not found'}), 404


@app.route('/api/ships/<name>', methods=['PUT'])
def update_ship(name):
    data = request.get_json()
    filename = f'{name}.json'
    del data['name']
    write_json(filename, data)

    weapons_map = {}
    for fname in list_configs('weapon_'):
        wname = fname.replace('.json', '')
        wdata = read_json(fname)
        wdata = merge_with_defaults(wdata, WEAPON_DEFAULTS)
        wderived = compute_weapon_derived(wdata)
        weapons_map[wname] = wderived['dps']

    saved = read_json(filename)
    saved = merge_with_defaults(saved, SHIP_DEFAULTS)
    derived = compute_ship_derived(saved, weapons_map)
    return jsonify({'name': name, 'data': saved, 'derived': derived})


@app.route('/api/ships', methods=['POST'])
def create_ship():
    data = request.get_json()
    name = data.pop('name', None)
    if not name:
        return jsonify({'error': 'name is required'}), 400
    filename = f'{name}.json'
    if os.path.exists(os.path.join(CONFIG_DIR, filename)):
        return jsonify({'error': f'Ship {name} already exists'}), 409
    data = merge_with_defaults(data, SHIP_DEFAULTS)
    write_json(filename, data)

    weapons_map = {}
    for fname in list_configs('weapon_'):
        wname = fname.replace('.json', '')
        wdata = read_json(fname)
        wdata = merge_with_defaults(wdata, WEAPON_DEFAULTS)
        wderived = compute_weapon_derived(wdata)
        weapons_map[wname] = wderived['dps']

    saved = read_json(filename)
    saved = merge_with_defaults(saved, SHIP_DEFAULTS)
    derived = compute_ship_derived(saved, weapons_map)
    return jsonify({'name': name, 'data': saved, 'derived': derived}), 201


@app.route('/api/ships/<name>', methods=['DELETE'])
def delete_ship(name):
    filename = f'{name}.json'
    path = os.path.join(CONFIG_DIR, filename)
    if os.path.exists(path):
        os.remove(path)
        return jsonify({'success': True})
    return jsonify({'error': 'Not found'}), 404


@app.route('/api/loot', methods=['PUT'])
def update_loot():
    data = request.get_json()
    write_json('loots.json', data)
    return jsonify(data)


@app.route('/api/upgrades', methods=['PUT'])
def update_upgrades():
    data = request.get_json()
    write_json('upgrades.json', data)
    return jsonify(data)


if __name__ == '__main__':
    print(f'Config directory: {CONFIG_DIR}')
    print(f'Found weapons: {[f.replace(".json","") for f in list_configs("weapon_")]}')
    print(f'Found ships: {[f.replace(".json","") for f in list_configs("ship_")]}')
    app.run(debug=True, port=8080)
