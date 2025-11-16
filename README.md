# Terminal-Based AI Survival Game MVP

This project is a terminal-based MVP designed to showcase emergent NPC behavior, personality, memory, and survival logic in a zombie apocalypse setting. The AI is powered by a locally hosted Large Language Model (LLM), which acts as the "brain" for each individual NPC.

## Architecture

This MVP is built on a few simple Python modules:
-   **`main.py`**: The main game loop that orchestrates the player, NPC, and zombie turns.
-   **`modules.py`**: Contains the core data structures for the world, NPCs (including the seed-based personality generator), player, and zombies.
-   **`llm_interface.py`**: Constructs a unique prompt for each NPC based on their personality and memories, and interfaces with the LLM to get their decision.

## How to Play

### 1. Set Up a Local LLM with Ollama

This game is designed to be powered by a powerful LLM running on your own machine. Ollama is the recommended tool for this.

-   **Download Ollama:** Go to [https://ollama.com/](https://ollama.com/) and download the application for your OS.
-   **Install Ollama:** Follow the installation instructions.
-   **Download a Model:** Open your terminal or command prompt and run the following command to download a powerful and efficient model like Llama 3:
    ```bash
    ollama run llama3
    ```
    This may take some time. Once it's complete, you can type `/bye` to exit the model prompt.
-   **Keep Ollama Running:** The Ollama application must be running in the background for the game to connect to it.

### 2. Set Up the Python Environment

-   **Install Python:** Ensure you have Python installed on your system.
-   **Install the `requests` Library:** This is required for communicating with the local LLM. Open your terminal and run:
    ```bash
    pip install requests
    ```

### 3. Connect the Game to Your Local LLM

1.  **Open `llm_interface.py`:** Open this file in a text editor.
2.  **Comment out the mock response:** Find this line:
    ```python
    response_json = mock_llm_response(npc, player_input)
    ```
    And add a `#` at the beginning to comment it out.
3.  **Uncomment the live API call:** Find the section below that line and remove the `#` from the beginning of each line to enable the live LLM call:
    ```python
    try:
        response_json = call_local_llm(prompt)
    except requests.exceptions.ConnectionError:
        # ... and so on
    ```
4.  **Choose Your Model (Optional):** In the `call_local_llm` function, you can change `"model": "llama3"` to any other model you have downloaded with Ollama (e.g., `"phi3"`).

### 4. Run the Game!

Open your terminal or command prompt, navigate to the directory where you saved these files, and run:
```bash
python main.py
```

The game will start. Type commands like "hello", "look around", or "ask about the zombies" to interact with the world and the NPCs.
