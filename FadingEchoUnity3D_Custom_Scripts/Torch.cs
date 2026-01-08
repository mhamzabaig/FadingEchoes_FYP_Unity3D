using UnityEngine;

public class Torch : Interactable
{
    public override string AnimationBool => "isPickingTorch";

    public override void StopInteracting(PlayerInteraction player)
    {
        player.DropTorch();
    }

    public override void Interact(PlayerInteraction player)
    {
        // Logic to pick up the torch
        player.PickUpTorch(this.transform);
        player.AttachToHand(this.transform);
        GetComponent<Collider>().enabled = false;
        GetComponent<Rigidbody>().useGravity = false;
        GetComponent<Rigidbody>().isKinematic = true;
    }

    
}
