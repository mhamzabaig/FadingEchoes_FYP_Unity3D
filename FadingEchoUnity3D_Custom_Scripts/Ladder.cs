using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ladder : Interactable
{
    public override string AnimationBool => "isClimbingLadder";

    public override void Interact(PlayerInteraction player)
    {
        player.ClimbLadder();
    }

    public override void StopInteracting(PlayerInteraction player)
    {
        throw new System.NotImplementedException();
    }
}
