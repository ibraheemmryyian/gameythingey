import json
import requests

LOCAL_LLM_URL = "http://localhost:11434/api/generate" # Default Ollama API endpoint

def get_next_turn(game_state, player_input):
    """
    Constructs the master prompt, sends it to a local LLM (currently mocked),
    and returns the new game state.
    """
    prompt = construct_master_prompt(game_state, player_input)

    # --- To use a live local LLM, comment out the line below ---
    llm_response_json = mock_llm_response(game_state, player_input)
    # --- And uncomment the lines below ---
    # try:
    #     llm_response_json = call_local_llm(prompt)
    # except requests.exceptions.ConnectionError as e:
    #     print(f"Connection Error: Could not connect to the local LLM at {LOCAL_LLM_URL}.")
    #     print("Please ensure your local LLM (e.g., Ollama) is running.")
    #     return game_state # Return old state on connection failure

    try:
        # The actual response from the LLM is often a string containing JSON.
        # We need to parse this string to get the JSON object.
        response_data = json.loads(llm_response_json)
        if isinstance(response_data, str):
             # If the response is a string, parse it again
            new_game_state = json.loads(response_data)
        else:
            new_game_state = response_data

        return new_game_state
    except json.JSONDecodeError:
        print("Error: The LLM response was not valid JSON.")
        return game_state

def construct_master_prompt(game_state, player_input):
    """Constructs the master prompt to be sent to the LLM."""
    # This prompt engineering is crucial. We instruct the LLM to act as the game engine.
    prompt = (
        "You are the AI Dungeon Master for a grim, text-based survival game. "
        "Your task is to generate the next turn of the game based on the current state and the player's action. "
        "You must return ONLY a single, raw JSON object that represents the *entire* new game state. "
        "Do not include any introductory text, apologies, or explanations outside of the JSON object. "
        "Be creative, immersive, and ensure the world reacts realistically to the player's actions.\\n\\n"
        f"Current Game State:\\n{json.dumps(game_state, indent=2)}\\n\\n"
        f"Player's Action: '{player_input}'\\n\\n"
        "Now, generate the complete JSON for the next game state. "
        "Update the world description, NPC dialogue, memories, and player stats as needed."
    )
    return prompt

def call_local_llm(prompt):
    """Sends the prompt to the local LLM and returns the response content."""
    payload = {
        "model": "llama3", # Or another model like "phi3"
        "prompt": prompt,
        "format": "json",
        "stream": False
    }
    response = requests.post(LOCAL_LLM_URL, json=payload)
    response.raise_for_status() # Raise an exception for bad status codes
    # The actual JSON game state is in the 'response' key of the Ollama API's JSON response
    return response.json()["response"]

def mock_llm_response(game_state, player_input):
    """Mocks the LLM response for testing purposes."""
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
