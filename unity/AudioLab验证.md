# Audio Lab · 方案 A 验证

独立场景 [AudioLab.unity](MelodyInAJar/Assets/MEJA/Scenes/AudioLab.unity) 用来比较 Unity 和 Max 对同一段声音的频谱读数。无需同时启动 Max。正式关卡的音乐、地形、碰撞和构建列表保持原样。

## 第一次打开

1. 用 Unity Hub 打开当前目录下的 `MelodyInAJar`，等 Unity 完成编译。工程版本为 6000.3.28f1。
2. 在停止播放的状态下，点顶部菜单 **MEJA → Audio Lab → 打开方案 A 测试场景**。也可在 Project 中双击 `Assets/MEJA/Scenes/AudioLab`。切换前如有未保存的关卡改动，先保存。
3. 点编辑器顶部的 ▶，切到 **Game**。图表在播放时创建。默认循环运行「双频 0.05」，监听关闭，静音时图表仍有读数。
4. 点「双频 0.10」，比较底部两行。原始振幅约翻倍，两个峰的位置不变。下方 32 段使用分贝刻度，柱高不会翻倍。
5. 点「玻璃音 6 s」。如果需要听声音，先选中玻璃音再点「监听已关」，然后点「重新播放」。约 2.7 秒时观察 2 kHz 附近的柱子。播完后柱子逐渐回落，最下方保留本轮最高值。监听开关会保留到下一次切换音源，切回双频前可以先关掉监听。
6. 点「停止」只保留已播部分的记录，点「重新播放」或任一音源会从头开始并清空旧峰值。编辑器顶部的 ▶ 用于退出播放模式。回到正式流程时打开 `Assets/MEJA/Scenes/Title`。

只想核对数字时，在停止播放状态下点 **MEJA → Audio Lab → 验证方案 A 读数**。它会在当前场景外读取素材并计算，不播放声音，也不会切换场景。若失败，弹窗和 Console 会列出未通过的检查。

## 对照读数

![玻璃音片段约 2.79 秒的 Unity 渲染图，底部记录的最强窗起点为 2.740 秒](docs/AudioLab-Glass.png)

下表的 Bin 是从 0 开始的频点编号。上图是原始振幅，下图是 32 段平滑后的相对高度。

| 输入 | Max 参考 | Unity 验证结果 |
| --- | --- | --- |
| 双频 0.05 | 1 kHz 为 46 / 22.56，8 kHz 为 372 / 22.01 | 两个峰均一致 |
| 双频 0.10 | 1 kHz 为 46 / 45.12，8 kHz 为 372 / 44.01 | 两个峰均一致 |
| 玻璃音 6 秒 | 95 / 39.67，约 2046 Hz | 95 / 39.67，最强窗起点 2.740 秒 |

- **当前**显示最近一次绘制时的频点及振幅。频点中心频率按 `Bin × 44100 / 2048` 换算。1 kHz 测试音的最近频点是 Bin 46，因此界面显示约 991 Hz。
- **本轮最高值**统计播放进度经过的每一个分析窗。玻璃音的短峰可能恰好落在画面刷新之间，播完看最下方的记录即可。「窗起点」相对于这 6 秒片段，约对应原始 WAV 的第 32.740 秒。
- **分析**固定使用素材的 44100 Hz。**设备**读取 Unity 当前的输出采样率。开启监听后，额外显示 [Unity 原生频谱](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/AudioSource.GetSpectrumData.html) 的峰位。本机 48000 Hz 下实测双峰为 43 和 341。此行使用输出声道 0，玻璃音的主图则分析左右声道均值。两种读数应分别核对。
- 如听不到声音，先确认「监听已开」、片段仍在播放，检查 Game 视图的 **Mute Audio** 和系统输出设备。查看频谱本身无需开启监听。

## 复核记录

2026-12-16，在隔离工程中运行。沿用 Max 检查页的双频和玻璃音参考结果。玻璃音来自工程内 `GlassAmbience.wav` 的第 30 至 36 秒，原文件该段的 PCM 与 Max 用的 `Glass_30-36s.wav` 逐字节一致。未修改素材响度。

- 周期 Hann 窗长 2048，步长 512。保留 0–1023 号频点。玻璃音开头缺失的采样补零，6 秒内共分析 516 个窗。
- 从 125 Hz 到 16 kHz 按对数分成 32 段。每段按左闭右开边界取峰值。相对分贝为 `20 × log10(max(10⁻⁹, 峰值 / 512))`，−72 至 −12 dB 映射到 0 至 1。上升时间常数 25 ms，下降 180 ms。
- 独立读取 Max 的 WAV 做 FFT，使用原 `Diagnostics/meja_compare.js` 的 A 方案处理结果。两端固定在第 33、66、99 毫秒等时间点取最近完成的一窗。181 次取样共 5792 个高度，Unity 和脚本的最大绝对差约 0.000163，平均绝对差约 0.0000115。菜单自检保留其中几个关键时刻，并核对停音回落。实时刷新受调度影响。
- Unity 播放模式测试覆盖默认静音、循环、按钮点击、切换音源、切换监听、停止、重播、自然播完、最高值保留和柱子回落。已检查 1280 × 720 渲染图。音画的主观同步感和其他设备仍需试听。

## 代码位置

| 文件 | 职责 |
| --- | --- |
| [LabSignal.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/LabSignal.cs) | 双频生成、截取玻璃音、保留立体声监听和单声道分析数据 |
| [HannSpectrum.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/HannSpectrum.cs) | FFT 与窗函数 |
| [ProfileABands.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/ProfileABands.cs) | 32 段边界、分贝映射和上升下降参数 |
| [LabSpectrum.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/LabSpectrum.cs) | 逐窗计算、按素材时间刷新和峰值保留 |
| [AudioLabPlayer.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/AudioLabPlayer.cs) | 跟随播放头、监听、Unity 原生峰位 |
| [LabPanel.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/LabPanel.cs) 和 [LabPlot.cs](MelodyInAJar/Assets/MEJA/Scripts/Runtime/AudioLab/LabPlot.cs) | 实验界面、图表及缩小显示时保留窄峰 |
| [AudioLabValidation.cs](MelodyInAJar/Assets/MEJA/Scripts/Editor/AudioLab/AudioLabValidation.cs) | 编辑器内静音自检与参考读数 |
