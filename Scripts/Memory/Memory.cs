namespace Memory
{
    public enum Sentiment
    {
        Positive,
        Neutral,
        Negative
    }

    [System.Serializable]
    public class Memory
    {
        public string Subject;      // e.g., "Player", "NPC_Brave1"
        public string Action;       // e.g., "GaveFood", "Attacked"
        public int Timestamp;       // e.g., The in-game day or hour
        public Sentiment Sentiment; // The emotional valence of the memory
    }
}
