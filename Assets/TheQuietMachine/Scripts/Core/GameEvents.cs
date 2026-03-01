using Unity.FPS.Game;
using UnityEngine;

namespace TheQuietMachine.Core
{
    public class BossPhaseChangedEvent : GameEvent
    {
        public int Phase;
    }

    public class BossDefeatedEvent : GameEvent
    {
        public GameObject Boss;
    }

    public class BladeActivatedEvent : GameEvent { }

    public class BladeDeactivatedEvent : GameEvent { }

    public class OverheatEvent : GameEvent { }

    public class OverheatRecoveredEvent : GameEvent { }

    public class ImplantWhisperEvent : GameEvent { }

    public class DungeonCompleteEvent : GameEvent { }

    public class SceneLoadedEvent : GameEvent
    {
        public string SceneName;
    }
}
