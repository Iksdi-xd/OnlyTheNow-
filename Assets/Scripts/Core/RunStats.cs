using System;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class RunStats : MonoBehaviour
    {
        private double? playingSince;
        private double elapsedPlayTime;

        public int Kills { get; private set; }
        public int RoomsCleared { get; private set; }
        public double ElapsedPlayTime => elapsedPlayTime + (playingSince is double start ? Time.timeAsDouble - start : 0d);
        public event Action<int> KillsChanged;

        internal void SetPlaying(bool playing)
        {
            if (playing)
                playingSince ??= Time.timeAsDouble;
            else
            {
                elapsedPlayTime = ElapsedPlayTime;
                playingSince = null;
            }
        }

        internal void RecordRoomCleared() => RoomsCleared++;

        public void RecordKill()
        {
            Kills++;
            KillsChanged?.Invoke(Kills);
        }
    }
}
