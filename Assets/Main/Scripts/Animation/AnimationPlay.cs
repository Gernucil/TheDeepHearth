using UnityEngine;

public class AnimationPlay : Animator
{
    public static void StartScene(Animation animateScreen) => animateScreen.Play("StartDarkScreen");
    public static void ShadeScreen(Animation animateScreen) => animateScreen.Play("LoadDarkScreen");
    public static void OpenDoor(Animation animateEnvironment) => animateEnvironment.Play("OpenDoor");
}
