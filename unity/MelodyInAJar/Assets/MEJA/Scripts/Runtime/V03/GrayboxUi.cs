using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MEJA.V03
{
    /// <summary>创建 1280×720 灰盒界面；坐标以画面中心为原点。</summary>
    public sealed class GrayboxUi : MonoBehaviour
    {
        private RectTransform viewport;
        private Font font;

        public void Initialize()
        {
            font = Font.CreateDynamicFontFromOSFont(new[] { "PingFang SC", "Microsoft YaHei", "Arial Unicode MS" }, 24);
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            GameObject root = new GameObject("灰盒界面", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.transform.SetParent(transform, false);
            Canvas canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 30;
            root.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            GameObject area = new GameObject("界面区域", typeof(RectTransform)); area.transform.SetParent(root.transform, false);
            viewport = area.GetComponent<RectTransform>(); viewport.anchorMin = viewport.anchorMax = new Vector2(.5f, .5f);
            viewport.sizeDelta = new Vector2(1280, 720); viewport.anchoredPosition = Vector2.zero;
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                GameObject events = new GameObject("灰盒事件系统", typeof(EventSystem), typeof(InputSystemUIInputModule));
                events.transform.SetParent(transform, false);
            }
            Resize();
        }

        private void LateUpdate() { Resize(); }
        private void Resize()
        {
            if (viewport != null && Screen.width > 0 && Screen.height > 0)
                viewport.localScale = Vector3.one * Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        }

        public Image Panel(string name, float x, float y, float width, float height, Color color, Transform parent = null)
        {
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Image));
            item.transform.SetParent(parent != null ? parent : viewport, false);
            RectTransform rect = item.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
            rect.anchoredPosition = new Vector2(x,y); rect.sizeDelta = new Vector2(width,height);
            Image image = item.GetComponent<Image>(); image.color = color; image.raycastTarget = false;
            return image;
        }

        public Text Label(string name, string value, float x, float y, float width, float height, int size = 24, Transform parent = null)
        {
            GameObject item = new GameObject(name, typeof(RectTransform), typeof(Text));
            item.transform.SetParent(parent != null ? parent : viewport, false);
            RectTransform rect = item.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
            rect.anchoredPosition = new Vector2(x,y); rect.sizeDelta = new Vector2(width,height);
            Text text = item.GetComponent<Text>(); text.font = font; text.text = value; text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter; text.color = Color.white; text.raycastTarget = false;
            return text;
        }

        public Button Button(string name, string label, float x, float y, float width, float height, Action action, Transform parent = null)
        {
            Image image = Panel(name,x,y,width,height,new Color(.20f,.33f,.34f,.96f),parent); image.raycastTarget = true;
            Button button = image.gameObject.AddComponent<Button>(); button.targetGraphic = image;
            button.onClick.AddListener(() => action?.Invoke());
            Label(name + "文字",label,0,0,width-8,height-4,22,image.transform);
            return button;
        }

        public Slider Slider(string name, float x, float y, float width, float value, Action<float> onChange, Transform parent = null)
        {
            GameObject item = DefaultControls.CreateSlider(new DefaultControls.Resources());
            item.name = name; item.transform.SetParent(parent != null ? parent : viewport, false);
            RectTransform rect = item.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = new Vector2(.5f,.5f);
            rect.anchoredPosition = new Vector2(x,y); rect.sizeDelta = new Vector2(width,28);
            Slider slider = item.GetComponent<Slider>(); slider.minValue = 0; slider.maxValue = 1; slider.value = value;
            slider.onValueChanged.AddListener(v => onChange?.Invoke(v));
            return slider;
        }
    }
}
