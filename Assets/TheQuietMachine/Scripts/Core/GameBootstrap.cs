using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TheQuietMachine.Core
{
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] string persistentSystemsScene = "01_PersistentSystems";
        [SerializeField] string firstDungeonScene = "Dungeon_BrokenVault";

        IEnumerator Start()
        {
            var persistentLoad = SceneManager.LoadSceneAsync(persistentSystemsScene, LoadSceneMode.Additive);
            yield return persistentLoad;

            Scene persistentScene = SceneManager.GetSceneByName(persistentSystemsScene);
            foreach (GameObject root in persistentScene.GetRootGameObjects())
            {
                DontDestroyOnLoad(root);
            }

            SceneLoader.LoadSceneAdditive(firstDungeonScene);
        }
    }
}
