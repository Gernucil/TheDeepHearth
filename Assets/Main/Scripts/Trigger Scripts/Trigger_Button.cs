using Assets.Main.Scripts.Global_Scripts;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Trigger_Button : MonoBehaviour
{
    [SerializeField] private Animation _loadScreenAnim;



    void OnTriggerEnter()
    {
        GlobalEventManager.OnCollide += SceneLoading;
    }
    private void SceneLoading()
    {
        StartCoroutine(LoadTime());
    }
    IEnumerator LoadTime()
    {
        AnimationPlay.ShadeScreen(_loadScreenAnim);
        yield return new WaitForSeconds(4f);
        GlobalEventManager.OnCollide -= SceneLoading;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        StopAllCoroutines();
    }
}
