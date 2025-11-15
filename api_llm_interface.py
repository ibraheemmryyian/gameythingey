import json

API_KEY = "YOUR_API_KEY_HERE" # IMPORTANT: Replace with your actual API key

def get_next_turn(game_state, player_input):
    """
    Constructs the master prompt, sends it to the LLM (currently mocked),
    and returns the new game state.
    """
    prompt = construct_master_prompt(game_state, player_input)

    # --- This is where the live API call would go ---
    # In a real implementation, you would use a library like 'requests'
    # to send the prompt to an LLM API and get a JSON string response.
    # For now, we use a mocked response.
    llm_response_json = mock_llm_response(game_state, player_input)
    # --- End of mocked section ---

    try:
        new_game_state = json.loads(llm_response_json)
        return new_game_state
    except json.JSONDecodeError:
        print("Error: The LLM response was not valid JSON.")
        return game_state # Return the old state if the new one is invalid

def construct_master_prompt(game_state, player_input):
    """Constructs the master prompt to be sent to the LLM."""
    prompt = (
        "You are the AI Dungeon Master for a grim, text-based survival game. "
        "Your task is to generate the next turn of the game based on the current state and the player's action. "
        "You must return a single JSON object that represents the *entire* new game state. "
        "Be creative, immersive, and ensure the world reacts realistically to the player's actions.\\n\\n"
        f"Current Game State:\\n{json.dumps(game_state, indent=2)}\\n\\n"
        f"Player's Action: '{player_input}'\\n\\n"
        "Now, generate the complete JSON for the next game state. "
        "Update the world description, NPC dialogue, memories, and player stats as needed."
    )
    return prompt

def mock_llm_response(game_state, player_input):
    """
    Mocks the LLM response for testing purposes.
    In a real implementation, this function would be replaced by a live API call.
    """
    new_state = game_state.copy()
    if "look around" in player_input.lower():
        new_state["world"]["description"] = "You take a closer look around the gas station. The shelves are mostly empty, but you spot a dusty can of beans behind the counter. The groaning outside seems to be getting louder."
        new_state["recent_events"].append("Player scouted the gas station interior.")
    elif "talk to hemlock" in player_input.lower():
        new_state["npcs"][0]["memories"].append("The player initiated conversation.")
        new_state["world"]["description"] = (
            "You approach Old Man Hemlock. He squints at you, his hand tightening on his shotgun. "
            "'What do you want?' he rasps. 'Don't try anything funny.'"
        )
    else:
        new_state["world"]["description"] = f"You tried to '{player_input}', but nothing much happened. The air remains tense and heavy."

    return json.dumps(new_state, indent=2)
