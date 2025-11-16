import time
import modules
import llm_interface

def main():
    """The main game loop."""
    player = modules.Player()

    # Generate NPCs
    player_ip = "127.0.0.1" # Using a mock IP for seeding
    timestamp = time.time()
    npcs = [modules.generate_npc(player_ip, timestamp, i) for i in range(3)]

    # Populate world with NPCs
    for npc in npcs:
        modules.world[npc['location']]['npcs'].append(npc)

    # Add some zombies
    modules.world['street']['zombies'].append(modules.Zombie())
    modules.world['catacombs']['zombies'].append(modules.Zombie())

    print("--- Zombie Apocalypse MVP ---")
    print("Type 'quit' to exit.")

    player_input = "You have just arrived." # Initial context for NPCs

    while True:
        # --- Display Current State ---
        current_zone = modules.world[player.location]
        print("\\n" + "="*80)
        print(f"Location: {player.location.upper()} - {current_zone['description']}")

        npcs_in_zone = [npc['name'] for npc in current_zone['npcs']]
        if npcs_in_zone:
            print(f"Nearby NPCs: {', '.join(npcs_in_zone)}")

        zombies_in_zone = len(current_zone['zombies'])
        if zombies_in_zone > 0:
            print(f"DANGER! There are {zombies_in_zone} zombies here!")

        print(f"Your Health: {player.health}")
        print("="*80)

        # --- Player Phase ---
        player_input = input("> ")

        if player_input.lower() in ["quit", "exit"]:
            print("Exiting the game. Goodbye!")
            break

        # --- NPC Phase ---
        print("\\n--- NPC Actions ---")
        for npc in npcs:
            if npc['health'] > 0:
                decision = llm_interface.get_npc_decision(npc, player_input, modules.world, player)
                npc['dialogue'] = decision['dialogue']
                print(f"{npc['name']}: {npc['dialogue']} (Action: {decision['action']})")
                # Here you would implement the logic for the NPC's action (e.g., moving, trading)

        # --- Zombie Phase ---
        modules.move_zombies(modules.world, player)
        modules.resolve_zombie_encounters(modules.world, player, npcs)

        # --- Check End Conditions ---
        if player.health <= 0:
            print("\\n--- You have died! GAME OVER ---")
            break

if __name__ == "__main__":
    main()
