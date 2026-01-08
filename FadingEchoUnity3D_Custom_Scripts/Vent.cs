using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vent : Interactable
{
    [SerializeField] Animator _ventAnimator;
    [SerializeField] AnimationClip _ventAnimationClip;

    


    private void Start()
    {
        _ventAnimator = GetComponent<Animator>();
        
        
    }

    // I will use this bool to animate Pull Animation of the player
    public override string AnimationBool => "";

   

    public override void Interact(PlayerInteraction player)
    {
        if (!LightSwitchController.GetLightButtonValue())
        {
            return;
        }
        else
        {
            _ventAnimator.enabled = true;
            _ventAnimator.Play(_ventAnimationClip.name);
            
        }
    }

    public override void StopInteracting(PlayerInteraction player)
    {
        throw new System.NotImplementedException();
    }

   
}
