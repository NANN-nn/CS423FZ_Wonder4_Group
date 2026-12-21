<div align="center">

# 夜尽之前
### END OF SHIFT

**监控里一切正常。直到你再看一眼。**

*Everything looks normal. Until you look again.*

![Unity](https://img.shields.io/badge/Unity-6000.4.10f1-202b33?logo=unity&logoColor=white)
![Genre](https://img.shields.io/badge/First_Person-Horror_%26_Puzzles-425e69)
![Language](https://img.shields.io/badge/Language-中文%20%2F%20English-536d64)

**CS423 · Wonder4** · 项目总览 / Project overview

[下载 / Downloads](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/releases/tag/quest-standalone-v0.1.0) · [启动 / Start](#开始体验--get-started) · [操作 / Controls](#操作--controls) · [中文介绍](#中文介绍) · [English](#english)

![控制室实机画面 · In-game control room](https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/control-room.png)

</div>

## 开始体验 / Get started

[下载安装包 / Download builds](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/releases/tag/quest-standalone-v0.1.0) · [Quest 安装指南 / Quest guide](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/Docs/QUEST_STANDALONE.md) · [串流指南 / Link guide](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-vr/Docs/QUEST_VR.md)

| 平台 / Platform | 启动方式 / Launch | 源码 / Source |
| --- | --- | --- |
| Quest 3 / 3S | 安装 `EndOfShift-Quest.apk`，在「未知来源」打开。Install the APK and launch **End of Shift** from **Unknown Sources**. | [`quest-standalone`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/quest-standalone) |
| Windows | 解压 `EndOfShift-Windows-PCVR.zip` 后运行 `EndOfShift.exe`。Extract the full ZIP and run the EXE. | [`final-delivery-native-ui`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/final-delivery-native-ui) |
| Windows + Quest Link | 连接头显后运行同一 Windows 包里的 `Play-VR.cmd`。Connect the headset through Link and run the launcher. | [`quest-vr`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/quest-vr) |

如果拿到课程项目压缩包，请在 `Builds/Quest` 或 `Builds/Windows` 中启动对应版本。用 Unity Hub 打开 `EndOfShift-Unity` 可查看源码。

In the course archive, use `Builds/Quest` or `Builds/Windows` for the builds. Open `EndOfShift-Unity` in Unity Hub to inspect the project. For a Git clone, open the root of the selected branch.

### 从源码运行 / Run from source

`main` 保留早期工程。要复现独立头显版，请使用下面的命令。桌面或串流开发请使用上表对应分支。

The source on `main` is an earlier version. To open the standalone project, install Git LFS and run the following. For desktop or PC VR development, select the corresponding branch above.

```bash
git lfs install
git clone --branch quest-standalone --single-branch https://github.com/NANN-nn/CS423FZ_Wonder4_Group.git End-of-Shift-Quest
cd End-of-Shift-Quest
git lfs pull
```

在 Unity Hub 中以 **6000.4.10f1** 打开项目，进入 `Assets/Resources/Scenes/first.unity`，点击 **Play**。

Open the project in Unity **6000.4.10f1**, load `Assets/Resources/Scenes/first.unity` and press **Play**. Choose **START → CONTINUE**, read the handbook, then sit at the monitors. Switch languages in **Settings → Language**.

## 操作 / Controls

### Quest 手柄 / Quest controllers

| 输入 / Input | 操作 / Action |
| --- | --- |
| 左摇杆 / Left stick | 移动，按下重新居中。Move and press to recenter. |
| 右摇杆 / Right stick | 左右转向，每次 30°。Snap turn by 30°. |
| 右握键 / Right grip | 拿取物品或操作设备。Pick up an object or interact. |
| 右扳机 / Right trigger | 点击面板或使用工具。Select a control or use a tool. |
| B / Y | B 放下，Y 返回或暂停。B drops an item. Y goes back or pauses. |

### 键盘与鼠标 / Keyboard and mouse

| 输入 / Input | 操作 | Action |
| :--- | :--- | :--- |
| **W A S D** | 移动 | Move |
| **鼠标 / Mouse** | 观察 | Look around |
| **E** | 交互、拿取、阅读 | Interact, pick up, read |
| **Q** | 放下手持物品 | Put down held items |
| **鼠标左键 / Left click** | 使用枪、探测器，点击界面 | Use equipment or select a control |
| **监控箭头 / Monitor arrows** | 切换监控 | Switch camera feeds |
| **ESC** | 关闭阅读与监控界面，或打开暂停 | Close the current view or pause |

气阀、电闸解谜中的 ESC 打开暂停，继续后回到当前解谜。暂停页侧边箭头切换音量页；笔记下方也有返回按钮。
During gas and breaker puzzles, ESC opens pause. Resuming returns to the puzzle. Side arrows switch to audio settings. Notes also have a back button below the page.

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
    <td width="50%"><img src="https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/start-menu.png" alt="动态开始页面 / Live start menu" width="100%"><br><b>夜班开始 · A shift begins</b><br>实时控制室、屏幕干扰与警示灯。<br>A live control room with screen interference and warning lights.</td>
    <td width="50%"><img src="https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/handbook-zh.png" alt="双页员工手册 / Two-page handbook" width="100%"><br><b>留给下一班的话 · For the next shift</b><br>双页手册和场景笔记承载规则与故事。<br>Rules and fragments of the story, left for you to read.</td>
  </tr>
  <tr>
    <td><img src="https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/gas-panel.png" alt="气阀调节 / Pressure regulation" width="100%"><br><b>稳住压力 · Keep it steady</b><br>按住与松开之间，稳住三个通道。<br>Balance hold and release across three channels.</td>
    <td><img src="https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/power-panel.png" alt="电闸解谜 / Breaker puzzle" width="100%"><br><b>重新接通 · Reconnect</b><br>旋转线路、彩灯顺序与三个独立拉杆。<br>Rotating contacts, colored signals, and three levers.</td>
  </tr>
</table>

<details>
<summary><b>英文手册 / English handbook</b></summary>

![English handbook](https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/handbook-en.png)

</details>

<details>
<summary><b>最终控制器 / Final controller · 轻微流程剧透 / Minor progression spoiler</b></summary>

![Final protocol controller](https://raw.githubusercontent.com/NANN-nn/CS423FZ_Wonder4_Group/final-delivery-native-ui/Docs/media/final-controller.png)

所有异常处理结束后，最终控制器解锁。选择后播放实时结局短镜头，画面居中、黑底，字幕位于下方。

Once the incidents are resolved, the final controller unlocks. Your choice leads into a real-time ending shot, centered against black with captions below.

</details>

## 项目文档 / Documentation

下表链接到 Quest 独立版工程。The links below point to the standalone Quest project.

| 文档 / Path | 内容 / Contents |
| :--- | :--- |
| [交付与测试指南 / Delivery guide](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/Docs/DELIVERY_GUIDE.md) | 交接、构建和测试快捷键 / Handover, builds, and test shortcuts (Chinese) |
| [项目架构 / Project guide](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/Docs/PROJECT_GUIDE.md) | 系统维护入口 / Architecture and maintenance |
| [原生 UI 改动 / Native UI notes](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/NATIVE_UI_README.md) | 界面与实时镜头 / Interfaces and real-time films |
| [素材记录 / Asset register](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/Docs/ASSET_REGISTER.md) · [音频 / Audio](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/ArtSource/AUDIO_SOURCES.md) | 素材和字体来源 / Asset and font credits |
| `Assets/scripts/Gameplay/` | 玩法、界面、双语、音频、结局 / Gameplay, UI, localization, audio, endings |
| `ArtSource/` | Blender 源文件与工具 / Blender sources and production tools |

### 制作说明 / Production notes

控制面板和手册由 Unity 原生界面绘制。开场与结局使用实时场景镜头。游戏中的鬼影在三张姿态贴图之间切换。

Unity draws the panels and handbook and renders the opening and endings in real time. The in-game shadow cycles through three poses.

[素材与制作记录 / Production credits](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/quest-standalone/Docs/ASSET_REGISTER.md#production-credits)

---

<div align="center">

**灯还亮着。你的值班还没有结束。**

*The lights are still on. Your shift isn't over yet.*

[NANN-nn / CS423FZ_Wonder4_Group](https://github.com/NANN-nn/CS423FZ_Wonder4_Group) · **最终交付版 / Final Delivery**

</div>
