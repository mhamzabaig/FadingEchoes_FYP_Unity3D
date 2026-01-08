using UnityEngine;


// This is an interface class which has only functions defination Not the body..
public abstract class Interactable : MonoBehaviour
{
    public abstract void Interact(PlayerInteraction player);
    public abstract void StopInteracting(PlayerInteraction player);
    public abstract string AnimationBool { get; }
}
