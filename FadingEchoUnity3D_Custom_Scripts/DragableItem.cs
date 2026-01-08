using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DragableItem : Interactable
{
    public override string AnimationBool => "isDraggingItem";

    public override void Interact(PlayerInteraction player)
    {
        player.dragItem(this.transform);
    }

    public override void StopInteracting(PlayerInteraction player)
    {
        
    }
}
