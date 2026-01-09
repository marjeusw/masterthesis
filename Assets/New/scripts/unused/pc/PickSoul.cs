using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class PickSoul : MonoBehaviour
{
    private int sceneNum = 1;
    public AnnouncementTIme announcement;
    public SceneFader fader;
    // Start is called before the first frame update
    private void Start()
    {
        //EventManager.PickSoulEvent += SceneChange;
    }

    private void OnTriggerEnter(Collider other)
    {
        //EventManager.StartPickSoulEvent();

        //set bool true in coroutine for this and when true, next time trigger here change scene
        if(announcement.announcementFinished)
        {
           
            fader.FadeAndLoad("Rooms", 1f);
        }
        
    }
    //not needed thx to fade and load
    //public void SceneChange()
    //{
    //    SceneManager.LoadScene(sceneNum);
    //}

}
