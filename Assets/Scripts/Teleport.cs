using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

// GameDev.tv Challenge Club. Got questions or want to share your nifty solution?
// Head over to - http://community.gamedev.tv

public class Teleport : MonoBehaviour
{
    [SerializeField] Transform teleportTarget;
    [SerializeField] GameObject player;
    [SerializeField] Light areaLight;
    [SerializeField] Light mainWorldLight;

    public bool canBeTeleported = true;
    
    public List<Transform> teleportTargets = new List<Transform>();

    private void OnEnable()
    {
        IlluminateArea();
    }

    void Start() 
    {
        canBeTeleported = true;
        // CHALLENGE TIP: Make sure all relevant lights are turned off until you need them on
        // because, you know, that would look cool.
    }

    void OnTriggerEnter(Collider other) 
    {
        // Challenge 2: TeleportPlayer();
        // Challenge 3: DeactivateObject();
        
        if (other.gameObject == player)
        {
            if(canBeTeleported)
                TeleportPlayer();
        }        
        DeactivateObject();
        // Challenge 4: IlluminateArea();
        IlluminateArea();
        // Challenge 5: StartCoroutine ("BlinkWorldLight");
        StartCoroutine(BlinkWorldLight());
        // Challenge 6: TeleportPlayerRandom();
        TeleportPlayerRandom();
    }

    void TeleportPlayer()
    {
        canBeTeleported = false;
        DeactivateObject();
        player.transform.position = teleportTarget.position;
        StartCoroutine(BlinkWorldLight());
    }

    void DeactivateObject()
    {
        
    }
    
    void IlluminateArea()
    {
        areaLight.intensity = 1;
    }

     IEnumerator BlinkWorldLight()
     {
         mainWorldLight.intensity = 0;
         yield return new WaitForSeconds(0.5f);
         mainWorldLight.intensity = 1;
     }

    void TeleportPlayerRandom()
    {
        player.transform.position = teleportTargets[UnityEngine.Random.Range(0, teleportTargets.Count)].position;
    }
}
