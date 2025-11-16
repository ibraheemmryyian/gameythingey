import random
import hashlib
import time

# --- World Module ---
world = {
    'street': {'npcs': [], 'zombies': [], 'description': "A desolate street littered with abandoned cars."},
    'building': {'npcs': [], 'zombies': [], 'description': "A dark, eerie abandoned office building."},
    'catacombs': {'npcs': [], 'zombies': [], 'description': "A network of damp, narrow tunnels beneath the city."}
}

# --- Player Module ---
class Player:
    def __init__(self):
        self.location = 'street'
        self.health = 100
        self.inventory = []

# --- NPC Module ---
def generate_npc(player_ip, timestamp, npc_index):
    """Generates a unique NPC based on a seed."""
    seed = int(hashlib.sha256(f"{player_ip}{timestamp}{npc_index}".encode()).hexdigest(), 16) % (10**8)
    rng = random.Random(seed)
    personality = {
        'bravery': rng.random(),
        'manipulative': rng.random(),
        'lonely': rng.random()
    }
    return {
        'name': f'NPC_{npc_index}',
        'personality': personality,
        'memory': {},
        'location': 'street',
        'health': 100,
        'dialogue': "" # To store what the NPC last said
    }

# --- Zombie Module ---
class Zombie:
    def __init__(self, location='street'):
        self.location = location
        self.health = 50

def move_zombies(world, player):
    """Moves zombies randomly between zones."""
    for zone in world.values():
        zombies_to_move = list(zone['zombies'])
        for zombie in zombies_to_move:
            if random.random() < 0.2: # 20% chance to move
                new_zone_name = random.choice(list(world.keys()))
                zone['zombies'].remove(zombie)
                world[new_zone_name]['zombies'].append(zombie)
                zombie.location = new_zone_name

def resolve_zombie_encounters(world, player, npcs):
    """Resolves combat if zombies are in the same location as player or NPCs."""
    player_zone = world[player.location]
    if player_zone['zombies']:
        print("\\n--- A zombie attacks you! ---")
        player.health -= 10
        player_zone['zombies'].pop(0) # Zombie is killed in the fight
        print("You fought it off, but you are injured.")

    for npc in npcs:
        npc_zone = world[npc['location']]
        if npc_zone['zombies']:
            # Brave NPCs are more likely to survive
            if random.random() < npc['personality']['bravery']:
                npc_zone['zombies'].pop(0)
                npc['memory']['last_event'] = "Successfully fought off a zombie."
            else:
                npc['health'] -= 20
                npc['memory']['last_event'] = "Was injured by a zombie."
