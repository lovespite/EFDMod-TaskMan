using Duckov.Quests;
using Duckov.Quests.UI;
using Duckov.UI;
using SodaCraft.Localizations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TaskMan
{
    public sealed class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        private View owner;
        private QuestViewDetails details;
        private Button skipButton;
        private Quest displayedQuest;
        private CanvasGroup taskInputs;

        protected override void OnAfterSetup()
        {
            View.OnActiveViewChanged += BindView;
            BindView();
        }

        protected override void OnBeforeDeactivate()
        {
            Detach();
        }

        private void OnDestroy()
        {
            Detach();
        }

        private void Detach()
        {
            View.OnActiveViewChanged -= BindView;
            ReleaseView();
        }

        private void BindView()
        {
            ReleaseView();
            var view = View.ActiveView;
            if (!(view is QuestView || view is QuestGiverView))
                return;

            var panel = view.GetComponent<QuestViewDetails>();
            var content = view.transform.Find("Content/Details/Content");
            if (!panel || !content || !content.GetComponent<VerticalLayoutGroup>())
            {
                Debug.LogWarning("[TaskMan] 找不到任务详情布局：" + view.name);
                return;
            }

            owner = view;
            details = panel;
            if (view is QuestGiverView)
            {
                // Skipped delivery objectives can still have a native submit button in history.
                var tasks = content.Find("Scroll View/Viewport/Content/Label_Tasks/Tasks");
                if (tasks)
                    taskInputs = tasks.gameObject.AddComponent<CanvasGroup>();
            }

            skipButton = CreateButton(content);
            skipButton.onClick.AddListener(SkipSelected);
            RefreshSelection();
        }

        private static Button CreateButton(Transform content)
        {
            var title = content.GetComponentInChildren<TextMeshProUGUI>(true);
            var row = new GameObject("TaskMan - Skip", typeof(RectTransform));
            row.SetActive(false);
            row.transform.SetParent(content, false);
            var layout = row.AddComponent<LayoutElement>();
            layout.minHeight = layout.preferredHeight = 60f;
            layout.flexibleWidth = 1f;

            var image = row.AddComponent<Image>();
            var button = row.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = new Color32(224, 201, 159, 255);
            colors.highlightedColor = colors.selectedColor = new Color32(249, 229, 193, 255);
            colors.pressedColor = new Color32(192, 165, 121, 255);
            button.colors = colors;

            var label = new GameObject("Label", typeof(RectTransform));
            var rect = (RectTransform)label.transform;
            rect.SetParent(row.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var text = label.AddComponent<TextMeshProUGUI>();
            if (title)
                text.font = title.font;
            text.fontSize = 24f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color32(50, 50, 50, 255);
            text.raycastTarget = false;
            label.AddComponent<TextLocalizor>().Key = "UI_Skip";
            return button;
        }

        private void LateUpdate()
        {
            // The two panels share a synchronous Target setter but no public selection event.
            if (skipButton && details)
                RefreshSelection();
        }

        private void RefreshSelection()
        {
            var quest = details.Target;
            displayedQuest = quest;
            bool canSkip = CanSkip(quest);
            if (skipButton.gameObject.activeSelf != canSkip)
                skipButton.gameObject.SetActive(canSkip);

            if (taskInputs)
            {
                bool allowInput = !quest || !quest.Complete;
                if (taskInputs.interactable != allowInput)
                    taskInputs.interactable = allowInput;
            }
        }

        private void SkipSelected()
        {
            if (!details || owner != View.ActiveView || details.Target != displayedQuest)
                return;

            TrySkipQuest(displayedQuest);
            if (skipButton && details)
                RefreshSelection();
        }

        private static bool CanSkip(Quest quest)
        {
            return quest && !quest.Complete && quest.Active;
        }

        internal static bool TrySkipQuest(Quest quest)
        {
            if (!CanSkip(quest))
                return false;

            quest.ForceComplete();
            // The vanilla completion panel settles automatic rewards when it closes.
            foreach (var reward in quest.Rewards)
            {
                if (reward && reward.AutoClaim && !reward.Claimed && !reward.Claiming)
                    reward.Claim();
            }
            return true;
        }

        private void ReleaseView()
        {
            if (skipButton)
            {
                skipButton.onClick.RemoveListener(SkipSelected);
                skipButton.gameObject.SetActive(false);
                Destroy(skipButton.gameObject);
            }
            if (taskInputs)
            {
                taskInputs.interactable = true;
                Destroy(taskInputs);
            }
            owner = null;
            details = null;
            displayedQuest = null;
            skipButton = null;
            taskInputs = null;
        }
    }
}
