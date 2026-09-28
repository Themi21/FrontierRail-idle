using UnityEngine;

namespace FrontierRail.Runtime
{
    internal static class FirstIdleLoopBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (Object.FindFirstObjectByType<FirstIdleLoopController>() != null)
            {
                return;
            }

            var root = new GameObject("[Frontier Rail] FRI-1 Prototype");
            root.AddComponent<FirstIdleLoopController>();
        }
    }
}
