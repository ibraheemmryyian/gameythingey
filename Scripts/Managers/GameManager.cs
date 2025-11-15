using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public List<NPC> npcs;
    public SaveManager saveManager;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        saveManager = GetComponent<SaveManager>();
        if (saveManager == null)
        {
            saveManager = gameObject.AddComponent<SaveManager>();
        }
    }

    void Start()
    {
        LoadNPCs();
    }

    void OnApplicationQuit()
    {
        SaveNPCs();
    }

    public void SaveNPCs()
    {
        saveManager.SaveNPCs(npcs);
    }

    public void LoadNPCs()
    {
        List<NPCData> npcDataList = saveManager.LoadNPCs();
        foreach (NPCData data in npcDataList)
        {
            NPC npc = FindNPCById(data.npcId);
            if (npc != null)
            {
                npc.transform.position = new Vector3(data.positionX, data.positionY, data.positionZ);
                npc.personality = data.personality;
                npc.memory.trustScore = data.trustScore;
            }
        }
    }

    private NPC FindNPCById(string id)
    {
        foreach (NPC npc in npcs)
        {
            if (npc.npcId == id)
            {
                return npc;
            }
        }
        return null;
    }
}
