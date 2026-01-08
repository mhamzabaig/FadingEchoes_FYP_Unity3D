using UnityEngine;

public class Switch : Interactable
{
    public override string AnimationBool => "isTogglingSwitch";
    [SerializeField] private LightSwitchController lightSwitchController;

    public override void Interact(PlayerInteraction player)
    {
        player.ToggleSwitchButton(lightSwitchController);
    }

    public override void StopInteracting(PlayerInteraction player)
    {
        
    }


}
