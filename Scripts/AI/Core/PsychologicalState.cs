using UnityEngine;

namespace AI.Core
{
    public enum Mood
    {
        Neutral,
        Content,
        Anxious,
        Hostile,
        Depressed
    }

    public class PsychologicalState : MonoBehaviour
    {
        public Traits traits;
        public Needs needs;

        public Mood currentMood;

        void Update()
        {
            needs.Decay();
            UpdateMood();
        }

        private void UpdateMood()
        {
            // Simple logic to determine mood based on needs and traits
            if (needs.Safety < 20)
            {
                currentMood = traits.Neuroticism > 0.5f ? Mood.Anxious : Mood.Hostile;
            }
            else if (needs.Hunger < 20)
            {
                currentMood = traits.Agreeableness < 0.5f ? Mood.Hostile : Mood.Anxious;
            }
            else if (needs.Social < 10)
            {
                currentMood = traits.Extraversion < 0.5f ? Mood.Depressed : Mood.Anxious;
            }
            else if (needs.Hunger > 80 && needs.Safety > 80)
            {
                currentMood = Mood.Content;
            }
            else
            {
                currentMood = Mood.Neutral;
            }
        }
    }
}
