# Local LLM-Powered Text Adventure Game

This project is a text-based adventure game powered by a locally hosted Large Language Model (LLM). The LLM acts as an "AI Dungeon Master," generating the entire game world, NPC interactions, and story in real-time based on your input.

## Architecture Overview

This game is designed to be a "black box" AI experience. There are no complex game mechanics or behavior trees. The entire game is driven by a simple loop:
1.  **Load State:** The game loads the current state of the world from `gamestate.json`.
2.  **Get Player Input:** You enter a command in plain English.
3.  **Prompt the LLM:** The entire game state and your command are combined into a "master prompt" that is sent to a local LLM.
4.  **Receive New State:** The LLM processes the prompt and returns a new `gamestate.json` file, which represents the next turn of the game.
5.  **Save and Repeat:** The new state is saved, the description is shown to you, and the loop continues.

## How to Play

### 1. Set Up a Local LLM with Ollama

This is the recommended and easiest way to run a powerful LLM on your own machine.

-   **Download Ollama:** Go to [https://ollama.com/](https://ollama.com/) and download the application for your operating system.
-   **Install Ollama:** Follow the installation instructions.
-   **Download a Model:** Open your terminal or command prompt and run the following command to download the Llama 3 model (a great, powerful model for this task):
    ```bash
    ollama run llama3
    ```
    This might take some time, as the model is several gigabytes. Once it's finished, you can type `/bye` to exit the model prompt.
-   **Keep Ollama Running:** The Ollama application must be running in the background for the game to connect to it.

### 2. Set Up the Python Environment

-   **Install Python:** If you don't have Python installed, download it from [https://www.python.org/](https://www.python.org/).
-   **Install the `requests` Library:** This library is needed to communicate with the local LLM. Open your terminal or command prompt and run:
    ```bash
    pip install requests
    ```

### 3. Connect the Game to Your Local LLM

1.  **Open `local_llm_interface.py`:** Open this file in a text editor.
2.  **Comment out the mock response:** Find this line:
    ```python
    llm_response_json = mock_llm_response(game_state, player_input)
    ```
    And add a `#` at the beginning to comment it out:
    ```python
    # llm_response_json = mock_llm_response(game_state, player_input)
    ```
3.  **Uncomment the live API call:** Find the section below that line and remove the `#` from the beginning of each line:
    ```python
    try:
        llm_response_json = call_local_llm(prompt)
    except requests.exceptions.ConnectionError as e:
        print(f"Connection Error: Could not connect to the local LLM at {LOCAL_LLM_URL}.")
        print("Please ensure your local LLM (e.g., Ollama) is running.")
        # ... and so on
    ```
4.  **Choose Your Model (Optional):** In the `call_local_llm` function, you can change `"model": "llama3"` to any other model you have downloaded with Ollama (e.g., `"phi3"`).

### 4. Run the Game!

Open your terminal or command prompt, navigate to the directory where you saved these files, and run:
```bash
python main.py
```

The game will start, and you can begin your adventure!
