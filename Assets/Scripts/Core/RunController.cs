using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OnlyTheNow
{
    // Let pending bullet impacts resolve before handling Esc and end-of-frame state changes.
    [DefaultExecutionOrder(100)]
    public sealed class RunController : MonoBehaviour
    {
        private enum State { Transition, Playing, Paused, LevelUp, Victory, Defeat }

        [SerializeField] private PlayerHealth player;
        [SerializeField] private RoomController room;
        [SerializeField] private ArenaCamera arenaCamera;
        [SerializeField] private FadeOverlay fade;
        [SerializeField] private XpSystem xp;
        [SerializeField] private CardChoiceUI cardChoice;
        [SerializeField] private RunStats runStats;
        [SerializeField] private RunScreens screens;

        private PlayerStats playerStats;
        private PlayerController playerControls;
        private PlayerParry playerParry;
        private State state;
        private double? victoryAt;
        private bool loadingScene;

        internal event Action<bool> OutcomeShown;
        internal event Action CardPicked;

        private void Awake()
        {
            Time.timeScale = 1f;
            playerStats = player.GetComponent<PlayerStats>();
            playerControls = player.GetComponent<PlayerController>();
            playerParry = player.GetComponent<PlayerParry>();
        }

        private void Start()
        {
            StartCoroutine(EnterRoom(fadeOut: false));
        }

        private void LateUpdate()
        {
            if (loadingScene)
                return;

            if (state == State.Paused)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                    Resume();
                return;
            }

            if (state == State.LevelUp)
            {
                if (cardChoice.ConfirmedCard is CardConfig card)
                {
                    CardPicked?.Invoke();
                    int replacementChoices = playerStats.ApplyCard(card);
                    xp.CompleteCardChoice(replacementChoices);
                    if (!ShowPendingCardChoice())
                        SetState(State.Playing);
                }

                return;
            }

            if (state != State.Playing)
                return;

            if (room.CanExit)
            {
                StartCoroutine(EnterRoom(fadeOut: true));
                return;
            }

            if (ShowPendingCardChoice())
                return;

            if (victoryAt is double readyAt && Time.timeAsDouble >= readyAt)
                ShowOutcome(State.Victory);
            else if (Input.GetKeyDown(KeyCode.Escape))
                SetState(State.Paused);
        }

        private void OnEnable()
        {
            player.HealthChanged += OnHealthChanged;
            room.RoomCleared += OnRoomCleared;
        }

        private void OnDisable()
        {
            player.HealthChanged -= OnHealthChanged;
            room.RoomCleared -= OnRoomCleared;
        }

        private void OnDestroy()
        {
            if (loadingScene)
                Time.timeScale = 1f;
        }

        private IEnumerator EnterRoom(bool fadeOut)
        {
            SetState(State.Transition);
            if (fadeOut)
            {
                xp.CollectRemainingOrbs();
                yield return fade.FadeTo(1f);
            }
            else
                fade.SetOpacity(1f);

            Arena arena = room.CreateNextRoom();
            playerControls.EnterArena(arena);
            arenaCamera.EnterArena(arena, playerControls);
            yield return fade.FadeTo(0f);

            SetState(State.Playing);
            room.StartWaves();
            ShowPendingCardChoice();
        }

        private bool ShowPendingCardChoice()
        {
            if (xp.PendingCardChoices == 0)
                return false;

            if (!cardChoice.TryShow(playerStats))
            {
                xp.ClearPendingCardChoices();
                return false;
            }

            SetState(State.LevelUp);
            return true;
        }

        private void OnRoomCleared()
        {
            if (state != State.Playing && state != State.LevelUp)
                return;

            runStats.RecordRoomCleared();
            xp.OnRoomCleared(room.IsLastRoom);
            if (room.IsLastRoom)
                victoryAt = Time.timeAsDouble + room.VictoryDelay;
        }

        private void ShowOutcome(State outcome)
        {
            SetState(outcome);
            bool won = outcome == State.Victory;
            screens.ShowOutcome(won, runStats, xp.Level);
            OutcomeShown?.Invoke(won);
        }

        private void OnHealthChanged(int hp)
        {
            if (hp > 0 || state == State.Defeat || state == State.Victory)
                return;

            StopAllCoroutines();
            fade.SetOpacity(0f);
            ShowOutcome(State.Defeat);
        }

        private void SetState(State next)
        {
            state = next;
            runStats.SetPlaying(state == State.Playing);
            Time.timeScale = state == State.Playing || state == State.Transition ? 1f : 0f;
            playerControls.enabled = state == State.Playing;
            playerParry.enabled = state == State.Playing;
            if (state != State.LevelUp)
                cardChoice.Hide();
            screens.SetPaused(state == State.Paused, playerStats);
        }

        public void Resume()
        {
            if (state == State.Paused && !loadingScene)
                SetState(State.Playing);
        }

        public void Restart() => LoadScene("Game");

        public void ReturnToMainMenu() => LoadScene("MainMenu");

        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        private void LoadScene(string sceneName)
        {
            if (loadingScene)
                return;

            loadingScene = true;
            SceneManager.LoadScene(sceneName);
        }
    }
}
