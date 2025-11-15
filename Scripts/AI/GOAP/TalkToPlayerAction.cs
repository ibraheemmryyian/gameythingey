using UnityEngine;
using World;

namespace AI.GOAP
{
    public class TalkToPlayerAction : GoapAction
    {
        private bool done = false;

        public TalkToPlayerAction()
        {
            addPrecondition("wantsToTalk", true);
            addEffect("hasTalked", true);
        }

        public override void Reset()
        {
            done = false;
        }

        public override bool IsDone()
        {
            return done;
        }

        public override bool CheckProceduralPrecondition(GameObject agent)
        {
            return WorldState.Instance.Player != null;
        }

        public override bool Perform(GameObject agent)
        {
            // Here you would display the dialogue from the LLM
            Debug.Log("NPC is talking to the player.");
            done = true;
            return true;
        }

        public override bool RequiresInRange()
        {
            return true;
        }
    }
}
