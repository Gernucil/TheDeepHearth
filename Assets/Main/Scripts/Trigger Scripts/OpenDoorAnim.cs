using Assets.Main.Scripts.Global_Scripts;
using UnityEditor.Build.Content;
using UnityEngine;

public class OpenDoorAnimTrig : MonoBehaviour
{
    [SerializeField] private Animation _open;

    void OnTriggerEnter()
    {
        GlobalEventManager.OnCollide += OpenDoors;
    }
    private void OpenDoors()
    {
        AnimationPlay.OpenDoor(_open);
        GlobalEventManager.OnCollide -= OpenDoors;
    }
}
