using System;
using System.Collections.Generic;
using Vintagestory.API.Common;

namespace DeathCorpses
{
    public static class ModSystemRegistry
    {
        private static readonly Dictionary<Type, ModSystem> _systems = new();

        public static void Register(ModSystem system) => _systems[system.GetType()] = system;

        public static T Get<T>() where T : ModSystem => (T)_systems[typeof(T)];

        /// <summary>
        /// Called by the Loader when a world session is disposed. The registry is static and its
        /// assembly can never be unloaded, so any system left here keeps the whole session alive.
        /// </summary>
        public static void Clear() => _systems.Clear();
    }
}
