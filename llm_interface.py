import json
import requests
import random

LOCAL_LLM_URL = "http://localhost:11434/api/generate"

def get_npc_decision(npc, player_input, world, player):
    """Gets the NPC's next action by prompting an LLM (or mocking it)."""
    prompt = construct_npc_prompt(npc, player_input, world, player)

    # --- To use a live local LLM, comment out the line below ---
    response_json = mock_llm_response(npc, player_input)
    # --- And uncomment the lines below ---
    # try:
    #     response_json = call_local_llm(prompt)
    # except requests.exceptions.ConnectionError:
    #     print(f"Connection Error: Could not connect to the local LLM for {npc['name']}.")
    #     return {"action": "wait", "dialogue": "..."}

    try:
        # The LLM's response is often a string of JSON, which needs to be parsed.
        response_data = json.loads(response_json)
        if isinstance(response_data, str):
            response_data = json.loads(response_data) # Parse again if needed
        return response_data
    except json.JSONDecodeError:
        print(f"Error: Invalid JSON from LLM for {npc['name']}.")
        return {"action": "wait", "dialogue": "..."}

def construct_npc_prompt(npc, player_input, world, player):
    """Constructs the specific prompt for an individual NPC."""
    prompt = (
        f"You are a character in a zombie apocalypse. Your name is {npc['name']}.\\n"
        f"Your personality is defined by these traits: {json.dumps(npc['personality'])}.\\n"
        f"Your current health is {npc['health']}.\\n"
        f"Your location is {npc['location']}.\\n"
        f"These are your recent memories: {json.dumps(npc['memory'])}.\\n"
        f"The player is in your location and says: '{player_input}'\\n"
        "Based on your personality and memories, what is your action and what do you say in response?\\n"
        "Your available actions are: 'attack player', 'form alliance', 'betray player', 'trade', 'move to <location>', 'scavenge', 'wait'.\\n"
        "You must return ONLY a single, raw JSON object with keys 'action' and 'dialogue'."
    )
    return prompt

def call_local_llm(prompt):
    """Sends a prompt to the local LLM and returns the response content."""
    payload = {
        "model": "llama3",
        "prompt": prompt,
        "format": "json",
        "stream": False
    }
    response = requests.post(LOCAL_LLM_URL, json=payload)
    response.raise_for_status()
    return response.json()["response"]

def mock_llm_response(npc, player_input):
    """Mocks the LLM response for testing, based on NPC personality."""
    if "hello" in player_input.lower():
        if npc['personality']['lonely'] > 0.7:
            return json.dumps({"action": "form alliance", "dialogue": "Oh, thank god, another person! We need to stick together."})
        if npc['personality']['manipulative'] > 0.7:
            return json.dumps({"action": "wait", "dialogue": "Hello there. What can I do for you?"})
        if npc['personality']['bravery'] > 0.7:
            return json.dumps({"action": "wait", "dialogue": "State your business."})

    # Default cautious action
    return json.dumps({"action": "wait", "dialogue": "I'm watching you."})
