# Unity 版第一关

查找玩法函数、正确顺序和素材替换方式，请参阅 [功能索引与素材替换](功能索引与素材替换.md)。

V0.3 三模式灰盒的入口、占位配置和验收步骤请参阅 [V0.3 灰盒使用与测试](V0.3灰盒使用与测试.md)。

对照 Max 检查音频频谱时，选择 **MEJA → Audio Lab → 打开方案 A 测试场景**。详见 [Audio Lab 方案 A 验证](AudioLab验证.md)。该场景独立运行，未加入正式构建。

节奏跑图和自由演奏已共用方案 A 的频谱计算。直接从 `Title` 开始，在模式选择页点击 **Debug Unlock** 即可快速体验。参见 [两个模式的频谱显示与调节](V0.3灰盒使用与测试.md#方案-a-频谱)。

使用 Unity Hub 打开 `MelodyInAJar` 项目，建议使用项目记录的 Unity 版本。场景在 `Assets/MEJA/Scenes`：从 `Title` 开始播放可体验完整流程。

进入关卡后自动播放清晰的开场旋律，完整播放后扣除一次提示，剩余两次可点击「旋律提示」播放模糊版本。旋律播放时背景音暂停，结束后渐入；暂停菜单会暂停并保留开场旋律的播放进度。

按 F 显现声音前，提示跟随角色；按 F 后隐藏。靠近声音按 E 收集，在底部排列后点击上方音符演奏。右上角菜单可以继续游戏、返回模式选择、返回标题或退出游戏；Esc 返回模式选择，R 重开练习。在 Unity 编辑器内点击退出会停止播放。

切换到其他应用时游戏和声音会暂停，切回后继续；如果切换前打开了暂停菜单，切回后仍需点击「继续游戏」。

素材和规则配置位于 `Assets/MEJA/SpringPuzzleConfig.asset`：`Full Melody` 是开场清晰旋律，`Hint` 是手动提示使用的模糊旋律，`Restored Melody` 是通关旋律，三者可分别替换。`Restored Melody` 留空时沿用 `Full Melody`，兼容已有配置。开场提示、背景声音与音序器播放由 `Scripts/Runtime/PuzzleAudio.cs` 管理；提示次数和收集、排序规则由 `PuzzleProgress.cs` 管理。

配置中的 `Glass Ambience` 同时用于标题和关卡探索阶段；标题通过 `Resources/TitleAudioReference.asset` 引用这份关卡配置。如果将来替换整份配置资源，而不是修改其中的音频字段，也需要在该引用资源中重新指定配置。

键鼠动作集中在 `Scripts/Runtime/GameInput.cs` 的 `KeyboardGameInput`；玩法通过 `IGameInputSource` 读取动作。后续手柄或触屏可实现该接口，并通过 `GameInput.SetSource` 接入。鼠标操作界面仍由 Unity 的 UI 事件系统处理。当前只实现键鼠控制。

角色跳跃时，`LandingPredictor.cs` 会根据当前速度、重力和场景中「站立区域」的碰撞体预测落点；预测结果保存在角色的 `PredictedLanding` 属性中。它不会改变角色速度或替代 Unity 的实际碰撞判定。站立面在关卡启动时读取，后续若增加移动平台，需要同步刷新预测数据。

通过 Unity 的 **File → Build Profiles** 构建独立程序时，应将 `Title` 放在第一位，并启用 `SpringLevel` 和 `SCN_MEJA_v03_Graybox`。代码修改后需要重新构建，已有的应用不会自动更新。

桌面应用图标使用 `Assets/MEJA/Art/GameIcon.png`。首次在编辑器中选择 **MEJA → 设置游戏图标**，将图片绑定到 Windows、macOS 和 Linux 的桌面图标槽位；随后重新构建应用。更换图标时，替换同名图片并保留 `.meta` 文件，Unity 会沿用原有引用。
