using System;
using System.Collections;
using Unity.FPS.Game;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheQuietMachine.Core
{
    public static class SceneLoader
    {
        public static void LoadSceneAdditive(string sceneName, Action onComplete = null)
        {
            var op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            if (op == null) return;

            op.completed += _ =>
            {
                var evt = new SceneLoadedEvent { SceneName = sceneName };
                EventManager.Broadcast(evt);
                onComplete?.Invoke();
            };
        }

        public static void UnloadScene(string sceneName, Action onComplete = null)
        {
            var op = SceneManager.UnloadSceneAsync(sceneName);
            if (op == null) return;
            op.completed += _ => onComplete?.Invoke();
        }

        public static void ReloadDungeon(MonoBehaviour coroutineHost, string dungeonScene)
        {
            coroutineHost.StartCoroutine(ReloadDungeonCoroutine(dungeonScene));
        }

        static IEnumerator ReloadDungeonCoroutine(string dungeonScene)
        {
            var unload = SceneManager.UnloadSceneAsync(dungeonScene);
            if (unload != null)
                yield return unload;

            var load = SceneManager.LoadSceneAsync(dungeonScene, LoadSceneMode.Additive);
            if (load != null)
                yield return load;

            var evt = new SceneLoadedEvent { SceneName = dungeonScene };
            EventManager.Broadcast(evt);
        }
    }
}
