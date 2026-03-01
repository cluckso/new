using UnityEngine;

namespace TheQuietMachine.Core
{
    public class AlignmentManager : MonoBehaviour
    {
        public enum Alignment { Neutral, Magic, Tech, Balanced }

        public Alignment CurrentAlignment = Alignment.Neutral;
    }
}
