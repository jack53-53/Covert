using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    public string SceneToLoad;
    public float MinimumLoadingTime = 3f;
    public AudioClip Muzak;

    void Start()
    {
        SoundFxManager.instance.PlaySoundClip(Muzak, this.transform, GameManagerScript.instance.SoundMusicVolume, 1f, 1f);
        string scenePath = SceneUtility.GetScenePathByBuildIndex(GameManagerScript.instance.LastScene + 1);
        SceneToLoad = System.IO.Path.GetFileNameWithoutExtension(scenePath); //a unity nao deixa as cenas dentro da memoria quando elas nao tao carregadas entao vou puxar dos assets
        StartCoroutine(LoadScene());
    }

    IEnumerator LoadScene()
    {
        float startTime = Time.realtimeSinceStartup;

        AsyncOperation operation = SceneManager.LoadSceneAsync(SceneToLoad);
        operation.allowSceneActivation = false;
        while (operation.progress < 0.9f)
        {
            yield return null;
        }

        while (Time.realtimeSinceStartup - startTime < MinimumLoadingTime)
        {
            yield return null;
        }

        operation.allowSceneActivation = true;
    }
}