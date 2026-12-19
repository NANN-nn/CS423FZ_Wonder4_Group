# 《夜尽之前》 · Quest 独立版交付

组员直接从这里开始。**头显版以 `quest-standalone` 分支为准**。安装包、预览和可选的 Windows 版本统一放在 [GitHub Release](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/releases/tag/quest-standalone-v0.1.0)。

| 想做什么 | 选哪个文件或分支 |
| --- | --- |
| 在 Quest 3／3S 上玩 | 下载 `EndOfShift-Quest.apk`。安装完成后可以拔线，在头显里独立运行 |
| 在 Windows 上试玩 | 解压 `EndOfShift-Windows-PCVR.zip`，打开 `EndOfShift.exe` |
| 在 Windows 上测试原来的串流模式 | 先进入 Quest Link，再运行 Windows 包里的 `Play-VR.cmd`。对应源代码分支为 [`quest-vr`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/quest-vr) |
| 修改独立版的文字、场景或玩法 | 从 [`quest-standalone`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/quest-standalone) 创建自己的分支。改完请把 PR 提回 `quest-standalone` |
| 查阅原有桌面交付 | [`final-delivery-native-ui`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/final-delivery-native-ui) |

## 安装到 Quest 3／3S

1. 为头显开启开发者模式，用 USB 数据线接到电脑，在头显里允许 USB 调试。[Meta 官方步骤](https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/)
2. 在 APK 所在目录运行下面两行。第一行列出设备，显示 `device` 后再执行第二行。也可以用 Meta Quest Developer Hub 安装同一个 APK。

   ```powershell
   adb devices
   adb install -r .\EndOfShift-Quest.apk
   ```

3. 戴上头显，在应用库的 **未知来源 / Unknown Sources** 里打开 **End of Shift**。安装完成后可以拔线。

转头或探身查看环境，左摇杆移动，右摇杆分段转向。用右手柄瞄准，青色圆环亮起时可以操作。右扳机点击面板或使用工具，右握键拿取或操作近处物品，右手 B 放下，左手 Y 返回或暂停。气阀按住扳机加压，松开减压。

![独立版气阀与手柄射线的 Unity 移动端画质预览](Docs/media/quest-standalone-preview.png)

## 打开 Unity 工程

用 Git 和 Git LFS 获取完整工程。仓库里的场景、模型、材质和音频都会随工程拉取。

```bash
git lfs install
git clone --branch quest-standalone --single-branch https://github.com/NANN-nn/CS423FZ_Wonder4_Group.git End-of-Shift-Quest
cd End-of-Shift-Quest
git lfs pull
```

使用 Unity **6000.4.10f1** 打开项目。主场景是 `Assets/Resources/Scenes/first.unity`。在编辑器里可以先用桌面操作检查排版和流程。要重新出 Quest APK，请安装 Unity Hub 的 Android Build Support、SDK & NDK Tools 和 OpenJDK，然后按 [独立版构建说明](Docs/QUEST_STANDALONE.md) 导出。

## 修改游戏中英文

| 内容 | 文件 |
| --- | --- |
| 中文翻译与英文匹配键 | [StationLanguageCatalog.cs](Assets/scripts/Gameplay/StationLanguageCatalog.cs) |
| 员工手册、编号笔记和便签的英文正文 | [OptionalPropInteraction.cs](Assets/scripts/Gameplay/OptionalPropInteraction.cs) |
| 主角心里话和流程提示 | [StationObjectiveAndPauseUI.cs](Assets/scripts/Gameplay/StationObjectiveAndPauseUI.cs) |
| 开始页和介绍页 | [ShiftStartMenu.cs](Assets/scripts/Gameplay/ShiftStartMenu.cs) |
| 结局与失败台词 | [ShiftEndingScreen.cs](Assets/scripts/Gameplay/ShiftEndingScreen.cs) |
| 最终控制器选择前的文字 | [FinalChoiceTerminal.cs](Assets/scripts/Gameplay/FinalChoiceTerminal.cs) |

只改中文时改翻译表右侧的中文值。改英文时，同时更新显示该句的源脚本和翻译表左侧的英文键。空格、标点和换行都参与匹配。手册的 `\n` 用于换行，`\f` 用于分开左右页。

改完后在 Settings 里来回切换中英文，检查手册、纸条、菜单和片尾。桌面编辑器进入值班后可按 **F11** 测试五个机器人在手册桌上的陈列。

## 验证范围

组报图 6–8 收录了 12 月 12 日的 Quest 真机画面。图 8 左侧为头显内的走廊暂停画面，右侧的气阀操作来自 Unity 移动端预览。三路监控轮流刷新，同一路画面两次更新至少间隔 99 毫秒。这是监控调度间隔，头显帧率尚未实测。

Figures 6–8 include Quest captures from 12 December. Figure 8 pairs a headset capture of the pause menu with a Unity mobile preview of the valve panel. The 99 ms minimum interval applies to each monitor feed. Headset frame times were not measured.

## English quick start

Download `EndOfShift-Quest.apk` from the [release](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/releases/tag/quest-standalone-v0.1.0), install it on a Quest 3 or 3S using Developer Mode and ADB, then launch **End of Shift** from **Unknown Sources**. The headset runs the game independently after installation.

For Unity edits, clone `quest-standalone` with Git LFS and open `Assets/Resources/Scenes/first.unity` in Unity 6000.4.10f1. For English text changes, update the source string and its matching key in `StationLanguageCatalog.cs`. Check both languages in Settings before opening a PR.

---


<div align="center">

# 夜尽之前
### END OF SHIFT

**监控里一切正常。直到你再看一眼。**

*Everything looks normal. Until you look again.*

![Unity](https://img.shields.io/badge/Unity-6000.4.10f1-202b33?logo=unity&logoColor=white)
![Genre](https://img.shields.io/badge/First_Person-Horror_%26_Puzzles-425e69)
![Language](https://img.shields.io/badge/Language-中文%20%2F%20English-536d64)
![Delivery](https://img.shields.io/badge/Version-Final_Delivery-8b7050)

[中文介绍](#中文介绍) · [English](#english) · [桌面版开始体验 / Desktop quick start](#桌面版开始体验--desktop-quick-start) · [操作 / Controls](#操作--controls)

![控制室实机画面 · In-game control room](Docs/media/control-room.png)

</div>

## 中文介绍

### 今晚，轮到你值班

上一班的人已经走了。地底下只剩下你、三台监控，以及一本留在桌上的员工手册。

桌上方的三张照片，分别对应下方三台监控的视角。夜班里，你要往返于控制台与现场，处理五起异常。监控里的变化，有时小到让你怀疑自己的记忆。走廊里多出来的东西、泄漏的气体、失灵的电路，都得在规定时间内处理。你可以回到座位上，再确认一遍。

但有些东西，已经离你更近了。

**《夜尽之前》是一款以地下实验设施为背景的单人第一人称恐怖解谜游戏。**在观察与行动之间往返，拼起前任值班者留下的线索，直到这场夜班把最后一个选择交到你手上。

### 一场夜班，不止是盯着屏幕

| 观察 | 处理 | 承受 |
| :--- | :--- | :--- |
| 切换三路监控，对照墙上的正常状态照片，发现不该出现的变化。 | 离开控制室，搬走异常物品、调节气阀、修复电闸，使用枪和探测器。 | 任务有时限。灯光与屏幕逐渐失常，鬼影也会在你迟疑时逼近。 |

```text
阅读手册 → 查看监控 → 发现异常 → 前往处理 → 回到监控
                         ↓
                   最后的选择 · 两种结局
```

- **异常物品**：把不属于这里的东西送进实验室的粉碎机。
- **气阀调节**：按住让压力上升，松开让它回落，在安全区域里稳住三个通道。
- **电闸修复**：旋转线路连接器，观察彩灯提示，再按顺序操作拉杆。
- **射击与探测**：面对射击室的异常身影，也别放过样本中的异样。
- **最后的抉择**：记录是否应该被送出去？设施是否应该被封锁？两种选择通向不同结局。

### 房间里也有人留下过生活

翻开手册，读一张折起的便签，播放一小段音乐，或者停下来吃点东西。五个藏在场景里的小机器人可以收集，收齐后会在控制室桌上一起展示。

故事藏在这些物件和笔记里，也藏在主角时不时冒出的心里话中。

## English

### Tonight, you're on duty

The last shift has gone home. Down here, it's just you, three monitors, and an employee handbook left on the desk.

Each photograph above the desk shows the same view as the monitor beneath it. Over five incidents, you leave the desk to investigate what changed and return to check the feeds. Changes on the monitors can be small enough to make you question your memory. An object in the corridor. A leaking valve. A failed circuit. Each incident needs your attention before time runs out. You can always return to your seat and check again.

But something else has been getting closer.

**End of Shift is a single-player, first-person horror puzzle game set in an underground research facility.** Move between observation and action, piece together the previous workers' notes, and face one final decision before the night is over.

### More than watching a screen

| Observe | Respond | Endure |
| :--- | :--- | :--- |
| Switch between three feeds and compare the rooms with their normal-state photographs. | Leave the control room, dispose of objects, regulate pressure, repair power, and use your gun and scanner. | Work against the clock as lights flicker, screens break down, and a shadow closes in. |

```text
Read the handbook → Watch the feeds → Spot a change → Respond → Return to the monitors
                                             ↓
                                  One final choice · Two endings
```

- **Unwanted objects:** carry what doesn't belong to the laboratory disposal unit.
- **Pressure regulation:** hold to raise pressure, release to lower it, and stabilize all three channels.
- **Power restoration:** rotate the circuit connectors, follow the colored light sequence, and operate the levers in order.
- **Shooting and scanning:** confront the figure in the shooting room and investigate irregular specimens.
- **A final decision:** send out the records or seal the facility. Each choice leads to its own ending.

### People lived here, too

Read a folded note, play a short piece of music, grab a snack, or search for the five small robots hidden around the station. Collect them all to see them displayed together on the control-room desk.

The story unfolds through those objects, the handbook, scattered notes, and the protagonist's thoughts.

## 游戏画廊 / Gallery

*当前交付版本的 Unity 实际画面 · Actual Unity captures from the delivery version.*

<table>
  <tr>
    <td width="50%"><img src="Docs/media/start-menu.png" alt="动态开始页面 / Live start menu" width="100%"><br><b>夜班开始 · A shift begins</b><br>实时控制室、屏幕干扰与警示灯。<br>A live control room with screen interference and warning lights.</td>
    <td width="50%"><img src="Docs/media/handbook-zh.png" alt="双页员工手册 / Two-page handbook" width="100%"><br><b>留给下一班的话 · For the next shift</b><br>双页手册和场景笔记承载规则与故事。<br>Rules and fragments of the story, left for you to read.</td>
  </tr>
  <tr>
    <td><img src="Docs/media/gas-panel.png" alt="气阀调节 / Pressure regulation" width="100%"><br><b>稳住压力 · Keep it steady</b><br>按住与松开之间，稳住三个通道。<br>Balance hold and release across three channels.</td>
    <td><img src="Docs/media/power-panel.png" alt="电闸解谜 / Breaker puzzle" width="100%"><br><b>重新接通 · Reconnect</b><br>旋转线路、彩灯顺序与三个独立拉杆。<br>Rotating contacts, colored signals, and three levers.</td>
  </tr>
</table>

<details>
<summary><b>英文手册 / English handbook</b></summary>

![English handbook](Docs/media/handbook-en.png)

</details>

<details>
<summary><b>最终控制器 / Final controller · 轻微流程剧透 / Minor progression spoiler</b></summary>

![Final protocol controller](Docs/media/final-controller.png)

所有异常处理结束后，最终控制器解锁。选择后播放实时结局短镜头，画面居中、黑底，字幕位于下方。

Once the incidents are resolved, the final controller unlocks. Your choice leads into a real-time ending shot, centered against black with captions below.

</details>

## 桌面版开始体验 / Desktop quick start

桌面键鼠版的原始交付分支为 `final-delivery-native-ui`。

The original keyboard-and-mouse delivery is on `final-delivery-native-ui`.

**Unity:** `6000.4.10f1` · **输入 / Input:** 键盘与鼠标 / Keyboard and mouse

以下步骤用于从 Unity 编辑器运行桌面版。

Follow these steps to run the desktop version in the Unity Editor.

### 1 · 下载 / Clone

安装 Git 与 Git LFS，然后执行。部分 Blender 源文件使用 LFS，推荐克隆获取完整文件。  
Install Git and Git LFS, then run the following. Some Blender sources use LFS; cloning retrieves the complete files.

```bash
git lfs install
git clone --branch final-delivery-native-ui --single-branch https://github.com/NANN-nn/CS423FZ_Wonder4_Group.git End-of-Shift-Final
cd End-of-Shift-Final
git lfs pull
```

### 2 · 打开 / Open

1. Unity Hub 安装 **6000.4.10f1**。  
   Install **Unity 6000.4.10f1** through Unity Hub.
2. **添加 → 从磁盘添加项目**，选择 `End-of-Shift-Final` 文件夹。  
   Choose **Add → Add project from disk**, then select `End-of-Shift-Final`.
3. 等待导入与编译完成，打开 **`Assets/Resources/Scenes/first.unity`**。  
   Wait for imports and compilation, then open **`Assets/Resources/Scenes/first.unity`**.
4. 点击 **▶ Play → START → CONTINUE**，从桌上的员工手册开始。  
   Click **▶ Play → START → CONTINUE**. Begin with the handbook on the desk.

开始页 **Settings → Language** 可切换中英文，设置会自动保存。  
Switch between English and Simplified Chinese in **Settings → Language**. Your preference is saved.

## 操作 / Controls

| 输入 / Input | 操作 | Action |
| :--- | :--- | :--- |
| **W A S D** | 移动 | Move |
| **鼠标 / Mouse** | 观察 | Look around |
| **E** | 交互、拿取、阅读 | Interact, pick up, read |
| **Q** | 放下手持物品 | Put down held items |
| **鼠标左键 / Left click** | 使用枪、探测器，点击界面 | Use equipment; operate UI |
| **监控箭头 / Monitor arrows** | 切换监控 | Switch camera feeds |
| **ESC** | 关闭阅读与监控界面，或打开暂停 | Close reading/camera views; otherwise pause |

气阀、电闸解谜中的 ESC 打开暂停，继续后回到当前解谜。暂停页侧边箭头切换音量页；笔记下方也有返回按钮。  
During gas and breaker puzzles, ESC opens pause; resuming returns to the puzzle. Side arrows switch to audio settings. Notes also have a back button below the page.

## 项目文档 / Documentation

| 文档 / Path | 内容 / Contents |
| :--- | :--- |
| [交付与测试指南 / Delivery guide](Docs/DELIVERY_GUIDE.md) | 交接、构建和测试快捷键 / Handover, builds, and test shortcuts (Chinese) |
| [项目架构 / Project guide](Docs/PROJECT_GUIDE.md) | 系统维护入口 / Architecture and maintenance |
| [原生 UI 改动 / Native UI notes](NATIVE_UI_README.md) | 界面与实时镜头 / Interfaces and real-time films |
| [素材记录 / Asset register](Docs/ASSET_REGISTER.md) · [音频 / Audio](ArtSource/AUDIO_SOURCES.md) | 素材和字体来源 / Asset and font credits |
| `Assets/scripts/Gameplay/` | 玩法、界面、双语、音频、结局 / Gameplay, UI, localization, audio, endings |
| `ArtSource/` | Blender 源文件与工具 / Blender sources and production tools |

### 制作说明 / Production notes

控制面板和手册由 Unity 原生界面绘制。开场与结局使用实时场景镜头。游戏中的鬼影在三张姿态贴图之间切换。

Unity draws the panels and handbook and renders the opening and endings in real time. The in-game shadow cycles through three poses.

[鬼影素材来源与开发辅助说明 / Artwork and development credits · Wonder4 report, ref. 14](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/Docs/ASSET_REGISTER.md#production-credits)

---

<div align="center">

**灯还亮着。你的值班还没有结束。**

*The lights are still on. Your shift isn't over yet.*

[NANN-nn / CS423FZ_Wonder4_Group](https://github.com/NANN-nn/CS423FZ_Wonder4_Group) · **最终交付版 / Final Delivery**

</div>
