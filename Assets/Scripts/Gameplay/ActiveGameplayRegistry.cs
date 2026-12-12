using System.Collections.Generic;
using UnityEngine;

namespace BumperTanks.Gameplay
{
    /// <summary>
    /// Tracks live gameplay actors so per-frame systems do not repeatedly scan the scene.
    /// Unity invokes these callbacks on the main thread.
    /// </summary>
    internal static class ActiveGameplayRegistry
    {
        internal static readonly List<TankController2D> Tanks = new();
        internal static readonly List<GemPickup> Gems = new();
        internal static readonly List<PowerUpPickup> PowerUps = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Tanks.Clear();
            Gems.Clear();
            PowerUps.Clear();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void RebuildForPlayModeWithoutSceneReload()
        {
            foreach (var tank in Object.FindObjectsByType<TankController2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                Add(Tanks, tank);
            foreach (var gem in Object.FindObjectsByType<GemPickup>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                Add(Gems, gem);
            foreach (var powerUp in Object.FindObjectsByType<PowerUpPickup>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                Add(PowerUps, powerUp);
        }

        internal static void Add(List<TankController2D> items, TankController2D item)
        {
            if (!items.Contains(item)) items.Add(item);
        }

        internal static void Remove(List<TankController2D> items, TankController2D item) => items.Remove(item);
        internal static void Add(List<GemPickup> items, GemPickup item) { if (!items.Contains(item)) items.Add(item); }
        internal static void Remove(List<GemPickup> items, GemPickup item) => items.Remove(item);
        internal static void Add(List<PowerUpPickup> items, PowerUpPickup item) { if (!items.Contains(item)) items.Add(item); }
        internal static void Remove(List<PowerUpPickup> items, PowerUpPickup item) => items.Remove(item);
    }
}
