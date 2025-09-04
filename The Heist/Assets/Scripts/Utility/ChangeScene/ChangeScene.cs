using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


enum Scenes
{
    LobbyScene,
    EasyLevel,
    MediumLevel,
    HardLevel
}

public class ChangeScene : MonoBehaviour
{
    [SerializeField]
    private Scenes scene = new Scenes();

    private bool changeSceneStarter = false;
    
    private Coroutine changeSceneCoroutine;
    private string sceneToLoad;

    public bool ChangeSceneStarter{
        get { return changeSceneStarter; }
        set
        {
            changeSceneStarter = value;
            if (changeSceneStarter)
            {
                if (changeSceneCoroutine != null) return;
                ChooseScene(scene);
                if (sceneToLoad == null) return;
                //changeSceneCoroutine = StartCoroutine(ChangeSceneCoroutine());
                SceneManager.LoadScene(sceneToLoad);
            }
           
        }
    }

    private void ChooseScene(Scenes choosedScene)
    {
        switch (choosedScene)
        {
            case Scenes.LobbyScene: sceneToLoad = "LobbyScene";
                break;            
            case Scenes.EasyLevel: sceneToLoad = "EasyLevel";
                break;            
            case Scenes.MediumLevel: sceneToLoad = "MediumLevel";
                break;            
            case Scenes.HardLevel: sceneToLoad = "HardLevel";
                break;
        }
    }

    //private IEnumerator ChangeSceneCoroutine()
    //{
    //    var loadScene = SceneManager.LoadSceneAsync(sceneToLoad);
    //    while (!loadScene.isDone)
    //    {
    //        yield return new WaitForEndOfFrame();
    //    }

    //}
}