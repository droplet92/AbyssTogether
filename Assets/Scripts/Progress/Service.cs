using System;
using UnityEngine;

namespace AbyssTogether.Progress
{
    // A service lives once for the whole game: the bootstrap scene registers it, and it survives scene loads.
    public abstract class Service<T> : MonoBehaviour where T : Service<T>
    {
        public static T Instance { get; private set; }

        public void Register()
        {
            if (Instance != null)
                throw new InvalidOperationException($"{typeof(T).Name} is already registered.");

            Instance = (T)this;
            DontDestroyOnLoad(gameObject);
            OnRegistered();
        }

        protected virtual void OnRegistered() { }
    }
}
