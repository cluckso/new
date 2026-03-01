using UnityEngine;

namespace TheQuietMachine.Core
{
    [System.Serializable]
    public class SaveData
    {
        public float PlayerHealth = 100f;
        public AlignmentManager.Alignment Alignment = AlignmentManager.Alignment.Neutral;
        public bool BossDefeated;
        public string LastScene = "Dungeon_BrokenVault";
    }

    public class SaveDataManager : MonoBehaviour
    {
        public SaveData CurrentSave = new SaveData();
    }
}
