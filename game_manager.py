import json

def load_game_state(filepath="gamestate.json"):
    """Loads the game state from a JSON file."""
    with open(filepath, 'r') as f:
        return json.load(f)

def save_game_state(state, filepath="gamestate.json"):
    """Saves the game state to a JSON file."""
    with open(filepath, 'w') as f:
        json.dump(state, f, indent=2)
