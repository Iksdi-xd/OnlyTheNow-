using TMPro;
using UnityEngine;

namespace OnlyTheNow
{
    public sealed class RoomHud : MonoBehaviour
    {
        [SerializeField] private RoomController room;
        [SerializeField] private TMP_Text roomLabel;
        [SerializeField] private TMP_Text waveLabel;

        private void OnEnable()
        {
            room.ProgressChanged += ShowProgress;
            ShowProgress();
        }

        private void OnDisable()
        {
            room.ProgressChanged -= ShowProgress;
        }

        private void ShowProgress()
        {
            roomLabel.text = room.RoomIndex > 0 ? $"Комната  {room.RoomIndex} / {room.TotalRooms}" : "";
            waveLabel.text = room.WaveNumber > 0 ? $"Волна  {room.WaveNumber} / {room.WaveCount}" : "";
        }
    }
}
