namespace AI.Core
{
    [System.Serializable]
    public class Needs
    {
        public float Hunger;   // The need for food and water
        public float Safety;   // The need to feel safe from harm
        public float Social;   // The need for social interaction
        public float Esteem;   // The need for self-esteem and respect
        public float Autonomy; // The need to feel in control of one's own life

        public void Decay()
        {
            // This would be called over time to decrease the needs
            Hunger -= 0.01f;
            Safety -= 0.01f;
            Social -= 0.01f;
            Esteem -= 0.01f;
            Autonomy -= 0.01f;
        }
    }
}
