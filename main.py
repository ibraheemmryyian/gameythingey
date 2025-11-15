import game_manager
import local_llm_interface

def main():
    """The main game loop."""
    game_state = game_manager.load_game_state()

    while True:
        print("\\n" + "="*80)
        print(game_state["world"]["description"])
        print("="*80)

        player_input = input("> ")

        if player_input.lower() in ["quit", "exit"]:
            print("Exiting the game. Goodbye!")
            break

        game_state = local_llm_interface.get_next_turn(game_state, player_input)
        game_manager.save_game_state(game_state)

if __name__ == "__main__":
    main()
