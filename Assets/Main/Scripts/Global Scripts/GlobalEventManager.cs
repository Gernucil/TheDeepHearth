using System;

namespace Assets.Main.Scripts.Global_Scripts
{
    public class GlobalEventManager
    {
        public static Action OnCollide;

        public static void SendCollide() => OnCollide?.Invoke();
    }
}