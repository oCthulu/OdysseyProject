using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheatManager : MonoBehaviour
{
    public GameObject playerCollider;
    public string noCollLayer;

    public bool playerIsInvincible { get => playerIsInvincibleForced | playerIsInvincibleTimeout; }

    [HideInInspector]
    public bool playerIsInvincibleForced;
    public bool playerIsInvincibleTimeout { get => Time.time <= playerInvincibilityExpirationTime; }

    float playerInvincibilityExpirationTime = -1;

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.LeftShift)){
            if(Input.GetKeyDown(KeyCode.S)){
                LevelManager.instance.LoadNextScene();
            }

            if(Input.GetKeyDown(KeyCode.I)){
                playerIsInvincibleForced = !playerIsInvincibleForced;
            }

            if(Input.GetKeyDown(KeyCode.R)){
                //grant 3 seconds of invincibility
                playerInvincibilityExpirationTime = Time.time + 3;
                LevelManager.instance.lossScreen.FadeOut();
                LevelManager.instance.curState = LevelState.Normal;

                CameraController.instance.persueTarget = true;
            }

            if(Input.GetKeyDown(KeyCode.F)){
                Ship.instance.transform.position = new Vector3(0, 0, LevelManager.instance.playerDistance);
                Ship.instance.transform.rotation = Quaternion.identity;
                Ship.instance.body.velocity = Vector3.zero;
            }
        }

        playerCollider.layer = playerIsInvincible? LayerMask.NameToLayer(noCollLayer) : 0;

        //idk why I put this in just why not
        if(Input.GetKeyDown("e")) Debug.Log("e");
    }
}
