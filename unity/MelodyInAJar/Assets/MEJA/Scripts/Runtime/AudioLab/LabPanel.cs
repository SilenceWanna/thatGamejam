using System;
using MEJA.V03;
using UnityEngine;
using UnityEngine.UI;

namespace MEJA.AudioLab
{
    /// <summary>实验面板借用工程现有的中文字体与自适应画布。界面按 1280×720 设计，参数和读数与图分开。</summary>
    internal sealed class LabPanel
    {
        private static readonly Color Paper = new Color32(236, 244, 248, 255);
        private static readonly Color Secondary = new Color32(169, 190, 201, 255);
        private static readonly Color Accent = new Color32(103, 229, 188, 255);
        private static readonly Color Warm = new Color32(255, 201, 113, 255);
        private static readonly Color Raised = new Color32(35, 52, 65, 255);
        private static readonly Color Surface = new Color32(21, 34, 45, 255);
        private readonly GrayboxUi ui;
        private readonly Button[] choices = new Button[3];
        private readonly Button listen;
        private readonly Button stop;
        private readonly LabPlot raw;
        private readonly LabPlot bands;
        private readonly Text status, native, rates, current, measurement, reference;
        private readonly RectTransform progress;
        private int lastRate;

        public LabPanel(GrayboxUi canvas, AudioLabPlayer player)
        {
            ui = canvas;
            int[] heights = { 10, 22, 36, 18, 28, 14 };
            for (int i = 0; i < heights.Length; i++)
                Block("音频标记", 40 + i * 7, 40 - heights[i] / 2f, 4, heights[i], Accent);

            Left("标题", "Audio Lab", 96, 39, 196, 32, Paper);
            Block("分隔", 285, 24, 1, 30, Raised);
            Left("配置", "方案 A    /    频谱验证", 307, 40, 330, 21, Accent);
            rates = Right("采样率", "", 1240, 40, 595, 18, Secondary);

            choices[0] = Control("双频 0.05", 40, 170, () => player.Play(LabInput.SoftTone));
            choices[1] = Control("双频 0.10", 218, 170, () => player.Play(LabInput.LoudTone));
            choices[2] = Control("玻璃音 6 s", 396, 180, () => player.Play(LabInput.Glass));
            Control("重新播放", 758, 148, player.Replay);
            stop = Control("停止", 914, 121, player.Stop);
            listen = Control("监听", 1043, 197, player.ToggleMonitor);

            status = Left("进度", "", 40, 147, 430, 18, Paper);
            native = Right("原生峰位", "", 1240, 147, 764, 17, Secondary);
            Block("进度底", 40, 169, 1200, 3, Raised);
            progress = Block("片段进度", 40, 169, 1200, 3, Accent).rectTransform;
            progress.pivot = new Vector2(0, .5f);
            progress.anchoredPosition = new Vector2(-600, 189.5f);

            Left("原始标题", "原始频谱", 40, 204, 150, 23, Warm);
            Left("量程", "1024 点   /   线性频率   /   0–60", 176, 205, 397, 17, Secondary);
            current = Right("瞬时读数", "", 1240, 204, 649, 19, Paper);
            raw = Plot("原始振幅", 228, 109);
            Axis(354, "0", "5.51 kHz", "11.03 kHz", "16.54 kHz", "22.05 kHz");

            Left("分段标题", "32 段峰值", 40, 396, 200, 23, Accent);
            Right("分段参数", "对数频率     /     −72 至 −12 dB     /     上升 25 ms     /     下降 180 ms", 1240, 396, 860, 17, Secondary);
            bands = Plot("频段高度", 421, 137);
            Axis(577, "125 Hz", "250", "500", "1 kHz", "2 kHz", "4 kHz", "8 kHz", "16 kHz");

            Block("实测底", 40, 609, 1200, 86, Surface);
            Block("实测色条", 40, 609, 4, 86, Accent);
            Left("实测标签", "Unity", 64, 633, 110, 19, Accent);
            Left("参考标签", "Max 参考", 64, 670, 110, 18, Secondary);
            measurement = Left("实测", "", 189, 633, 1030, 19, Paper);
            reference = Left("参考", "", 189, 670, 1030, 18, Secondary);
        }

        /// <summary>选中音源时同步显示本机已测的 Max 对照数据。</summary>
        public void Select(LabInput input)
        {
            for (int i = 0; i < choices.Length; i++) Highlight(choices[i], (int)input == i);
            reference.text = input switch
            {
                LabInput.SoftTone => "1 kHz    Bin 46   /   22.56                 8 kHz    Bin 372   /   22.01",
                LabInput.LoudTone => "1 kHz    Bin 46   /   45.12                 8 kHz    Bin 372   /   44.01",
                _ => "玻璃音最强窗    Bin 95   /   2046 Hz   /   39.67         约 2.74 s"
            };
        }

        public void SetMonitor(bool enabled)
        {
            Highlight(listen, enabled);
            listen.GetComponentInChildren<Text>().text = enabled ? "监听已开" : "监听已关";
        }

        public void Present(AudioLabPlayer player, string nativeReading)
        {
            var spectrum = player.Spectrum;
            if (spectrum == null) return;
            int outputRate = AudioSettings.outputSampleRate;
            if (lastRate != outputRate || rates.text.Length == 0)
            {
                lastRate = outputRate;
                rates.text = $"分析  {LabSignal.TestRate} Hz      /      设备  {outputRate} Hz";
            }
            bool glass = player.Selected == LabInput.Glass;
            bool playing = player.Playing;
            bool ended = player.Completed;
            native.text = nativeReading;
            stop.interactable = playing;
            string mode = playing ? "播放中" : ended ? "已播完" : "已停止";
            status.text = glass
                ? $"{mode}     {player.Seconds:0.00} / 6.00 s"
                : $"{mode}     1 kHz + 8 kHz    ·    循环";
            progress.sizeDelta = new Vector2(glass ? 1200f * Mathf.Clamp01((float)player.Seconds / 6f) : 0, 3);

            raw.Show(spectrum.Bins);
            bands.Show(spectrum.Bands.Heights);
            int k = spectrum.PeakBin;
            float peak = spectrum.Bins[k];
            current.text = peak <= 0 ? "当前峰值   0.00" :
                $"当前   Bin {k}   /   {Hz(k)} Hz   /   {peak:0.00}";
            if (glass)
            {
                measurement.text = spectrum.Record <= 0 ? "等待玻璃音" :
                    $"本轮最高值    Bin {spectrum.RecordBin}   /   {Hz(spectrum.RecordBin)} Hz   /   {spectrum.Record:0.00}         窗起点  {spectrum.RecordTime:0.000} s";
            }
            else if (playing && spectrum.Frames > 0)
            {
                int a = spectrum.LowBin, b = spectrum.HighBin;
                measurement.text = $"1 kHz    Bin {a}   /   {spectrum.Bins[a]:0.00}                 8 kHz    Bin {b}   /   {spectrum.Bins[b]:0.00}";
            }
            else if (playing) measurement.text = "正在读取双频…";
        }

        private static int Hz(int bin) => Mathf.RoundToInt((float)bin * LabSignal.TestRate / HannSpectrum.Size);

        private Button Control(string title, float x, float width, Action onClick)
        {
            Button button = ui.Button(title, title, x + width / 2 - 640, 266, width, 48, onClick);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.GetComponentInChildren<Text>().fontSize = 20;
            Highlight(button, false);
            return button;
        }

        private static void Highlight(Button button, bool active)
        {
            button.targetGraphic.color = active ? Accent : Raised;
            button.GetComponentInChildren<Text>().color = active ? Surface : Paper;
        }

        private LabPlot Plot(string name, float top, float height)
        {
            var backdrop = Block(name, 40, top, 1200, height, Surface);
            var go = new GameObject(name + "绘图", typeof(RectTransform), typeof(LabPlot));
            var plot = go.GetComponent<LabPlot>();
            plot.raycastTarget = false;
            var rect = plot.rectTransform;
            rect.SetParent(backdrop.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return plot;
        }

        private void Axis(float centerY, params string[] labels)
        {
            Left("左边界", labels[0], 40, centerY, 114, 16, Secondary);
            for (int i = 1; i < labels.Length - 1; i++)
            {
                float center = 40 + 1200f * i / (labels.Length - 1);
                Text tick = Left("刻度", labels[i], center - 74, centerY, 148, 16, Secondary);
                tick.alignment = TextAnchor.MiddleCenter;
            }
            Right("右边界", labels[labels.Length - 1], 1240, centerY, 116, 16, Secondary);
        }

        private Image Block(string name, float x, float y, float w, float h, Color color) =>
            ui.Panel(name, x + w / 2 - 640, 360 - y - h / 2, w, h, color);

        private Text Right(string name, string value, float right, float y, float w, int size, Color color)
        {
            Text label = Left(name, value, right - w, y, w, size, color);
            label.alignment = TextAnchor.MiddleRight;
            return label;
        }

        private Text Left(string name, string value, float x, float y, float w, int size, Color color)
        {
            Text label = ui.Label(name, value, x + w / 2 - 640, 360 - y, w, size + 16, size);
            label.alignment = TextAnchor.MiddleLeft;
            label.color = color;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            return label;
        }
    }
}
