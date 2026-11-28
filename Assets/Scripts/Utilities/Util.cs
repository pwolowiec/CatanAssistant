using Gameplay;
using UnityEngine;

namespace Utilities
{
    internal static class Util
    {
        public static void DisableUntilGameplay(Behaviour behaviour)
        {
            behaviour.enabled = false;

            Object.FindObjectOfType<GameplayStarter>().GameplayStarted += () =>
            {
                // ReSharper disable once ConditionIsAlwaysTrueOrFalse - sometimes is actually null
                if (behaviour != null) 
                    behaviour.enabled = true;
            };
        }
    }
}
