using UnityEngine;

namespace FrontierRail.Runtime
{
    internal static class FrontierValleyBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindAnyObjectByType<FrontierValleyController>() != null)
            {
                return;
            }

            var root = new GameObject("[Frontier Rail] Frontier Valley");
            root.AddComponent<FrontierValleyController>();
        }
    }
}
