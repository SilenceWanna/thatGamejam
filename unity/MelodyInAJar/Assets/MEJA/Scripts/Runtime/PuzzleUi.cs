using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MEJA
{
    /// <summary>创建并刷新常驻声音库、四拍槽位、提示按钮和暂停菜单。</summary>
    public sealed class PuzzleUi : MonoBehaviour
    {
        private static readonly SoundFragment[] LibraryOrder =
            { SoundFragment.Wind, SoundFragment.Bird, SoundFragment.Rain, SoundFragment.Sprout };
        private readonly List<Image> libraryIcons = new List<Image>();
        private readonly List<Image> slotIcons = new List<Image>();
        private SpringPuzzleController controller;
        private Canvas canvas;
        private RectTransform canvasRect;
        private Image hintTop;
        private Image hintButton;
        private Image playHit;
        private GameObject revealPrompt;
        private GameObject collectPrompt;
        private GameObject pausePanel;
        private Image dragGhost;
        private Font font;
        private SoundFragment? selected;

        /// <summary>使用 1280×720 的设计坐标创建界面和鼠标事件系统。</summary>
        public void Initialize(SpringPuzzleController puzzle)
        {
            controller = puzzle;
            font = Font.CreateDynamicFontFromOSFont(new[] { "PingFang SC", "Microsoft YaHei", "Arial Unicode MS" }, 18);
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("音序器界面", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            CanvasScaler scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            GameObject viewport = new GameObject("游戏界面区域", typeof(RectTransform));
            viewport.transform.SetParent(root.transform, false);
            canvasRect = viewport.GetComponent<RectTransform>();
            canvasRect.anchorMin = canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
            canvasRect.anchoredPosition = Vector2.zero;
            canvasRect.sizeDelta = new Vector2(1280f, 720f);
            UpdateViewportScale();
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject events = new GameObject("音序器事件系统", typeof(EventSystem), typeof(InputSystemUIInputModule));
                events.transform.SetParent(transform, false);
            }

            SpringPuzzleConfig config = controller.Config;
            CreateImage("上遮罩", config.topMask, 640, 34, 1280, 116, false);
            CreateImage("下遮罩", config.bottomMask, 640, 666, 1280, 108, false);
            CreateImage("声音库底栏", config.bar, 640, 650, 680, 99, false);
            CreateImage("演奏说明", config.hintText, 640, 96, 275, 65, false);
            hintTop = CreateImage("提示次数", config.hintTops[3], 640, 50, 270, 80, false);

            for (int i = 0; i < LibraryOrder.Length; i++)
            {
                float x = 390 + i * 112;
                Image hit = CreateHit("声音库 " + LibraryOrder[i], x, 650, 70, 70);
                Image icon = CreateChildImage(hit.transform, "图标", config.GetFragment(LibraryOrder[i]).icon, 48, 48);
                icon.preserveAspect = true;
                libraryIcons.Add(icon);
                hit.gameObject.AddComponent<PuzzleTokenHandler>().Configure(this, LibraryOrder[i], -1);
            }
            for (int i = 0; i < controller.Progress.SlotCount; i++)
            {
                float x = 470 + i * 88;
                Image slot = CreateImage("排序槽 " + (i + 1), config.slot, x, 568, 62, 62, true);
                Image icon = CreateChildImage(slot.transform, "槽位图标", null, 42, 42);
                icon.preserveAspect = true;
                icon.enabled = false;
                slotIcons.Add(icon);
                slot.gameObject.AddComponent<PuzzleTokenHandler>().Configure(this, null, i);
            }

            hintButton = CreateImage("旋律提示", config.slot, 862, 57, 108, 35, true);
            CreateText(hintButton.transform, "旋律提示", 15, new Color32(255, 241, 207, 255), 108, 35);
            AddButton(hintButton, controller.HearHint);
            playHit = CreateHit("播放排列", 544, 50, 74, 74);
            AddButton(playHit, controller.Perform);
            Image reset = CreateImage("重置排列", config.reset, 870, 650, 66, 66, true);
            AddButton(reset, controller.ResetArrangement);
            Image menu = CreateImage("暂停菜单", config.menu, 1200, 67, 88, 82, true);
            AddButton(menu, controller.OpenMenu);

            revealPrompt = CreatePrompt("按F显现");
            collectPrompt = CreatePrompt("按 E 收集");
            revealPrompt.SetActive(false);
            collectPrompt.SetActive(false);
            CreatePauseMenu();
        }

        /// <summary>根据收集、排列、提示和锁定状态刷新界面。</summary>
        public void Refresh()
        {
            PuzzleProgress progress = controller.Progress;
            for (int i = 0; i < LibraryOrder.Length; i++)
            {
                bool collected = progress.HasCollected(LibraryOrder[i]);
                float alpha = collected ? 1f : 0.25f;
                if (selected == LibraryOrder[i]) alpha *= 0.6f;
                libraryIcons[i].color = new Color(1f, 1f, 1f, alpha);
            }
            for (int i = 0; i < slotIcons.Count; i++)
            {
                SoundFragment? id = progress.GetSlot(i);
                slotIcons[i].enabled = id.HasValue;
                if (id.HasValue) slotIcons[i].sprite = controller.Config.GetFragment(id.Value).icon;
            }
            int topIndex = Mathf.Clamp(progress.HintsRemaining, 0, controller.Config.hintTops.Length - 1);
            hintTop.sprite = controller.Config.hintTops[topIndex];
            hintButton.color = new Color(1f, 1f, 1f,
                !controller.Audio.Busy && !progress.Completed && progress.HintsRemaining > 0 ? 1f : 0.4f);
            playHit.raycastTarget = !controller.Audio.Busy && progress.CanPerform() && !controller.IsPaused;
        }

        /// <summary>将 F 和 E 提示跟随角色及最近的声音位置。</summary>
        public void UpdatePrompts(bool showReveal, Vector3 playerPosition, Vector3? nearbyPosition)
        {
            revealPrompt.SetActive(showReveal);
            if (showReveal) SetWorldPosition(revealPrompt, playerPosition + new Vector3(0.88f, 0.6f, 0f), true);
            collectPrompt.SetActive(nearbyPosition.HasValue);
            if (nearbyPosition.HasValue) SetWorldPosition(collectPrompt, nearbyPosition.Value + Vector3.up * 0.54f);
        }

        /// <summary>点击声音库时选择并试听，未收集的声音不可操作。</summary>
        public void ClickLibrary(SoundFragment id)
        {
            if (controller.IsLocked || !controller.Progress.HasCollected(id)) return;
            selected = selected == id ? null : id;
            if (selected.HasValue) controller.Audio.PlayEffect(controller.Config.pickUp);
            controller.Audio.PlayEffect(controller.Config.GetFragment(id).note);
            Refresh();
        }

        /// <summary>点击已填槽位取消放置，点击空槽位放入选中元素。</summary>
        public void ClickSlot(int index)
        {
            if (controller.IsLocked) return;
            if (controller.Progress.GetSlot(index).HasValue)
            {
                if (controller.Progress.Remove(index)) controller.Audio.PlayEffect(controller.Config.remove);
                selected = null;
                Refresh();
            }
            else if (selected.HasValue) Place(selected.Value, index);
        }

        public SoundFragment? GetSlot(int index) => controller.Progress.GetSlot(index);
        public bool CanDrag(SoundFragment id) => !controller.IsLocked && controller.Progress.HasCollected(id);
        public void ClearSelection() { selected = null; }

        /// <summary>将声音放入槽位，原来已放置时交换位置。</summary>
        public void Place(SoundFragment id, int index)
        {
            if (controller.IsLocked || !controller.Progress.Place(id, index)) return;
            selected = null;
            controller.Audio.PlayEffect(controller.Config.place);
            Refresh();
        }

        /// <summary>创建跟随鼠标的图标影像，并播放拿起音效。</summary>
        public void BeginDrag(SoundFragment id, Vector2 screenPosition)
        {
            EndDrag();
            dragGhost = CreateImage("拖动影像", controller.Config.GetFragment(id).icon, 640, 360, 48, 48, false);
            dragGhost.preserveAspect = true;
            dragGhost.transform.SetAsLastSibling();
            controller.Audio.PlayEffect(controller.Config.pickUp);
            MoveDrag(screenPosition);
        }

        public void MoveDrag(Vector2 screenPosition)
        {
            if (dragGhost != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out Vector2 local))
                dragGhost.rectTransform.anchoredPosition = local;
        }

        public void EndDrag()
        {
            if (dragGhost != null) Destroy(dragGhost.gameObject);
            dragGhost = null;
        }

        /// <summary>显示或隐藏暂停菜单。</summary>
        public void ShowMenu(bool visible)
        {
            pausePanel.SetActive(visible);
            if (visible) { revealPrompt.SetActive(false); collectPrompt.SetActive(false); EndDrag(); }
        }

        /// <summary>基础练习完成后提示可以进入节奏跑图。</summary>
        public void ShowRhythmUnlocked()
        {
            Text notice = CreateText(canvasRect, "节奏跑图已解锁 · 按 Esc 返回模式选择", 20,
                new Color32(255, 241, 207, 255), 650, 50);
            notice.rectTransform.anchoredPosition = new Vector2(0f, 220f);
        }

        private Image CreateImage(string name, Sprite sprite, float x, float y, float width, float height, bool raycast)
        {
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Image));
            item.transform.SetParent(canvasRect, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x - 640f, 360f - y);
            rect.sizeDelta = new Vector2(width, height);
            Image image = item.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = raycast;
            return image;
        }

        private Image CreateHit(string name, float x, float y, float width, float height)
        {
            Image image = CreateImage(name, null, x, y, width, height, true);
            image.color = new Color(1f, 1f, 1f, 0f);
            return image;
        }

        private Image CreateChildImage(Transform parent, string name, Sprite sprite, float width, float height)
        {
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Image));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(width, height);
            Image image = item.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            return image;
        }

        private Text CreateText(Transform parent, string value, int size, Color color, float width, float height)
        {
            GameObject item = new GameObject(value, typeof(RectTransform), typeof(Text));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(width, height);
            Text text = item.GetComponent<Text>();
            text.font = font;
            text.text = value;
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = color;
            text.raycastTarget = false;
            return text;
        }

        private static void AddButton(Image image, UnityEngine.Events.UnityAction action)
        {
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
        }

        private GameObject CreatePrompt(string label)
        {
            Image background = CreateImage(label, null, 640, 360, 108, 32, false);
            background.color = new Color(0.97f, 0.96f, 0.92f, 0.97f);
            CreateText(background.transform, label, 15, new Color32(53, 76, 63, 255), 108, 32);
            return background.gameObject;
        }

        private void SetWorldPosition(GameObject item, Vector3 worldPosition, bool keepInside = false)
        {
            Camera camera = Camera.main;
            if (camera == null) return;
            Vector2 screen = camera.WorldToScreenPoint(worldPosition);
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screen, null, out Vector2 local))
            {
                RectTransform rect = item.GetComponent<RectTransform>();
                if (keepInside)
                {
                    float halfWidth = rect.rect.width * 0.5f;
                    float halfHeight = rect.rect.height * 0.5f;
                    local.x = Mathf.Clamp(local.x, canvasRect.rect.xMin + halfWidth, canvasRect.rect.xMax - halfWidth);
                    local.y = Mathf.Clamp(local.y, canvasRect.rect.yMin + halfHeight, canvasRect.rect.yMax - halfHeight);
                }
                rect.anchoredPosition = local;
            }
        }

        /// <summary>将界面缩放到与摄像机相同的 16:9 游戏区域。</summary>
        private void LateUpdate()
        {
            UpdateViewportScale();
        }

        private void UpdateViewportScale()
        {
            if (canvasRect == null || Screen.width <= 0 || Screen.height <= 0) return;
            float scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            canvasRect.localScale = Vector3.one * scale;
        }

        private void CreatePauseMenu()
        {
            Image shade = CreateImage("暂停遮罩", null, 640, 360, 1280, 720, true);
            shade.color = new Color(0.12f, 0.18f, 0.15f, 0.65f);
            pausePanel = shade.gameObject;
            Image panel = CreateChildImage(shade.transform, "菜单底板", controller.Config.bar, 420, 370);
            Text title = CreateText(panel.transform, "游戏暂停", 25, new Color32(255, 241, 207, 255), 300, 45);
            title.rectTransform.anchoredPosition = new Vector2(0f, 137f);
            CreateMenuButton(panel.transform, "继续游戏", 78f, controller.ContinueGame);
            CreateMenuButton(panel.transform, "模式选择", 18f, controller.ReturnToModeMenu);
            CreateMenuButton(panel.transform, "返回标题", -42f, controller.ReturnToTitle);
            CreateMenuButton(panel.transform, "退出游戏", -102f, controller.QuitGame);
            pausePanel.SetActive(false);
        }

        private void CreateMenuButton(Transform parent, string label, float y, UnityEngine.Events.UnityAction action)
        {
            Image image = CreateChildImage(parent, label, controller.Config.slot, 220, 50);
            image.rectTransform.anchoredPosition = new Vector2(0f, y);
            image.raycastTarget = true;
            CreateText(image.transform, label, 20, new Color32(64, 81, 67, 255), 220, 50);
            AddButton(image, action);
        }
    }
}
