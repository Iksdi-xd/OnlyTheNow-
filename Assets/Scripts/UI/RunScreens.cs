using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    public sealed class RunScreens : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private TakenCardsPanel takenCards;
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private Button victoryRestartButton;
        [SerializeField] private TMP_Text victoryStats;
        [SerializeField] private GameObject defeatPanel;
        [SerializeField] private Button defeatRestartButton;
        [SerializeField] private TMP_Text defeatStats;

        internal void SetPaused(bool paused, PlayerStats playerStats)
        {
            pausePanel.SetActive(paused);
            if (paused)
            {
                takenCards.Show(playerStats.CardStacks);
                resumeButton.Select();
            }
        }

        internal void ShowOutcome(bool won, RunStats stats, long level)
        {
            var elapsed = TimeSpan.FromSeconds(stats.ElapsedPlayTime);
            TMP_Text summary = won ? victoryStats : defeatStats;
            summary.text = $"Время  {(long)elapsed.TotalMinutes:00}:{elapsed.Seconds:00}\n" +
                $"Комнат пройдено  {stats.RoomsCleared}\n" +
                $"Убийств  {stats.Kills}\n" +
                $"Уровень  {level}";

            GameObject panel = won ? victoryPanel : defeatPanel;
            Button restart = won ? victoryRestartButton : defeatRestartButton;
            panel.SetActive(true);
            restart.Select();
        }
    }
}
