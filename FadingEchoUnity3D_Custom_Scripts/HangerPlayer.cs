using UnityEngine;
using System.Collections;

public class HangerPlayer : MonoBehaviour
{
    public Animator truckAnimator;
    public Animator hangerDoorAnimator;
    public Animator JackAnimator;
    public float delay = 0.3f;
    public float jackdelay = 0.8f;

    private bool isInTriggerZone = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TriggerZone"))
        {
            isInTriggerZone = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("TriggerZone"))
        {
            isInTriggerZone = false;
        }
    }

    void Update()
    {
        if (isInTriggerZone && Input.GetKeyDown(KeyCode.Z))
        {
            StartCoroutine(PlayAnimations());
        }
    }

    IEnumerator PlayAnimations()
    {
        JackAnimator.SetTrigger("PlayJackAnim");
        // Jack Sound Added 
        SoundManager.Instance.PlaySound("JackSound");
        
        yield return new WaitForSeconds(jackdelay);
        
        truckAnimator.SetTrigger("PlayTruckAnim");
        SoundManager.Instance.PlaySound("JeepSound");
        yield return new WaitForSeconds(delay);
        hangerDoorAnimator.SetTrigger("PlayHangerDoorAnim");
    
    }
}
