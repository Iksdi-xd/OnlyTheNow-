using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace OnlyTheNow
{
    public sealed class CardChoiceUI : MonoBehaviour
    {
        [SerializeField] private CardPool pool;
        [SerializeField] private GameObject panel;
        [SerializeField] private RectTransform row;
        [SerializeField] private CardView cardPrefab;
        [SerializeField] private Button confirmButton;

        private readonly List<CardView> views = new List<CardView>();
        private IReadOnlyList<CardConfig> offers = Array.Empty<CardConfig>();
        private int shownFrame;
        private int selectedSlot = -1;

        internal CardConfig ConfirmedCard { get; private set; }

        private void OnEnable() => confirmButton.onClick.AddListener(Confirm);

        private void OnDisable() => confirmButton.onClick.RemoveListener(Confirm);

        internal bool TryShow(PlayerStats stats)
        {
            offers = pool.Deal(stats);
            if (offers.Count == 0)
            {
                Hide();
                return false;
            }

            ClearSelection();
            shownFrame = Time.frameCount;
            for (int i = 0; i < offers.Count; i++)
            {
                if (i == views.Count)
                {
                    int slot = i;
                    CardView view = Instantiate(cardPrefab, row);
                    view.Button.onClick.AddListener(() => Select(slot));
                    views.Add(view);
                }

                CardConfig card = offers[i];
                views[i].Bind(card, stats.GetStacks(card), i + 1);
                views[i].gameObject.SetActive(true);
            }

            for (int i = offers.Count; i < views.Count; i++)
                views[i].gameObject.SetActive(false);

            panel.SetActive(true);
            return true;
        }

        internal void Hide()
        {
            panel.SetActive(false);
            offers = Array.Empty<CardConfig>();
            ClearSelection();
        }

        private void Update()
        {
            int keyboardChoices = Mathf.Min(offers.Count, 3);
            for (int i = 0; i < keyboardChoices; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
                    Select(i);
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                Confirm();
        }

        private void Select(int slot)
        {
            if (Time.frameCount <= shownFrame || slot >= offers.Count || slot == selectedSlot || ConfirmedCard != null)
                return;

            if (selectedSlot >= 0)
                views[selectedSlot].SetSelected(false);

            selectedSlot = slot;
            views[selectedSlot].SetSelected(true);
            confirmButton.interactable = true;
        }

        private void Confirm()
        {
            if (selectedSlot < 0 || ConfirmedCard != null)
                return;

            ConfirmedCard = offers[selectedSlot];
            confirmButton.interactable = false;
        }

        private void ClearSelection()
        {
            if (selectedSlot >= 0)
                views[selectedSlot].SetSelected(false);

            selectedSlot = -1;
            ConfirmedCard = null;
            confirmButton.interactable = false;
        }
    }
}
