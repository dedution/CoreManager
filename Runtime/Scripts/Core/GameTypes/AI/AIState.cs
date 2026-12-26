using System.Collections;
using System.Collections.Generic;
using core.gameplay;
using UnityEngine;

namespace core.AI
{
    // Reference state
    public class AIState_Default : State<CharacterActor>
    {
        public AIState_Default()
        {
        }

        public override void EnterState(CharacterActor npc)
        {
            Debug.Log(npc.gameObject.name + " entered Default State.");
        }

        public override void ExitState(CharacterActor npc)
        {
            Debug.Log(npc.gameObject.name + " exited Default State.");
        }

        public override void UpdateState(CharacterActor npc)
        {
            //Debug.Log(npc.gameObject.name + " updating default State.");
        }
    }
}