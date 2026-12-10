# 最终版本协作入口

**请以 `final-delivery-native-ui` 分支作为最终版本，并在此分支上修改中英文。**

本分支对应去掉大部分 AI 图像后的原生 UI 最终版。本次同步包含最终 Windows 导出时使用的机器人陈列修复，以及监控故障着色器修复，游戏名称与全屏设置同步最终导出配置。五个机器人集齐后会在员工手册桌上显示，并播放展示镜头。

`quest-standalone` 分支以该桌面最终版为基础，提供 Quest 3／3S 独立 APK。安装、手柄操作和构建步骤见 [Quest 独立版说明](Docs/QUEST_STANDALONE.md)。`quest-vr` 分支提供 [Windows 串流版](Docs/QUEST_VR.md)。

## 获取这一版

```bash
git lfs install
git clone --branch final-delivery-native-ui --single-branch https://github.com/NANN-nn/CS423FZ_Wonder4_Group.git End-of-Shift-Final
cd End-of-Shift-Final
git lfs pull
```

已有克隆请先提交自己的修改，再切换到 `final-delivery-native-ui` 并执行 `git pull --ff-only` 与 `git lfs pull`。通过 Unity 6000.4.10f1 打开项目，在 `Assets/Resources/Scenes/first.unity` 进入 Play。

## 修改中英文的位置

| 需要修改的内容 | 文件 |
| --- | --- |
| 中文翻译与英文源句对应表 | [StationLanguageCatalog.cs](Assets/scripts/Gameplay/StationLanguageCatalog.cs) |
| 英文员工手册、编号笔记和便签正文 | [OptionalPropInteraction.cs](Assets/scripts/Gameplay/OptionalPropInteraction.cs) |
| 英文流程心里话和阶段提示 | [StationObjectiveAndPauseUI.cs](Assets/scripts/Gameplay/StationObjectiveAndPauseUI.cs) |
| 开始页与介绍页英文源句 | [ShiftStartMenu.cs](Assets/scripts/Gameplay/ShiftStartMenu.cs) |
| 结局和失败字幕英文源句 | [ShiftEndingScreen.cs](Assets/scripts/Gameplay/ShiftEndingScreen.cs) |
| 最终控制器选择前的英文心里话 | [FinalChoiceTerminal.cs](Assets/scripts/Gameplay/FinalChoiceTerminal.cs) |

只改中文时，修改 `StationLanguageCatalog.Chinese` 中对应项的中文值。改英文时，同步修改显示该句的源脚本及词典左侧的英文键，保持完全一致。句子使用整段匹配，空格、换行和标点也属于匹配内容。保留 `\n` 换行、`\f` 左右页分隔和富文本标签的用途。新增显示文字使用 `StationLocalization.Set` 接入语言绑定。

完成后在 Settings 中来回切换中文和英文，检查手册双页、其他纸张、心里话、菜单及结局的显示和排版。Windows 构建验证之外，Unity 编辑器可在进入值班、站立且关闭其他界面时按 **F11** 一键测试五机器人展示。

## 本次同步的最终修复

- `RobotDeskCollection` 复用导入的 GPU 网格，解决独立运行程序中复制不可读网格导致陈列机器人不可见的问题，并正确保留共享网格生命周期。
- `OptionalPropInteraction` 自动发现道具时排除桌面陈列副本，防止再次收集。
- `MonitorFault.shader` 将局部变量改为 `scanRow`，修复着色器编译兼容问题。
- 该机器人修复与 2026-11-05 Windows 最终导出源文件对应。当时的构建成功，日志记录五个陈列对象均已启用。本次同步另复核现有五组规则测试。

**English handoff** — This is the final native UI delivery branch. Use `final-delivery-native-ui` for Chinese and English copy edits. It includes the standalone-player robot display fix. When changing an English source string, update the matching dictionary key in `StationLanguageCatalog.cs` as well. Check both languages in Unity after editing.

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

[中文介绍](#中文介绍) · [English](#english) · [开始体验 / Play](#开始体验--get-started) · [操作 / Controls](#操作--controls)

![控制室实机画面 · In-game control room](Docs/media/control-room.png)

</div>

## 中文介绍

### 今晚，轮到你值班

上一班的人已经走了。地底下只剩下你、三台监控，以及一本留在桌上的员工手册。

墙上的照片记录着房间原本的样子。监控里的变化，有时小到让你怀疑自己的记忆。走廊里多出来的东西、泄漏的气体、失灵的电路，都得在规定时间内处理。你可以回到座位上，再确认一遍。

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

The photographs on the wall show how the rooms should look. Changes on the monitors can be small enough to make you question your memory. An object in the corridor. A leaking valve. A failed circuit. Each incident needs your attention before time runs out. You can always return to your seat and check again.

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

## 开始体验 / Get started

**最终交付版 / Final delivery:** `final-delivery-native-ui`  
**Unity:** `6000.4.10f1` · **输入 / Input:** 键盘与鼠标 / Keyboard and mouse

仓库提供完整 Unity 源项目，当前通过 Unity 编辑器运行。  
This repository contains the complete Unity source project. Run the current delivery in the Unity Editor.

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

本版本使用原生绘制的控制面板与纸张 UI，开始页和结局通过 Unity 场景实时渲染。游戏过程中的鬼影保留 AI 生成贴图，代码与设计有 AI 辅助；历史美术资源状态见素材记录。第三方素材沿用各自授权。

This version uses native geometry for panels and paper UI, with Unity-rendered scenes for the menu and endings. In-game ghost cutouts remain AI-generated; code and design were AI-assisted. See the asset register for historical artwork. Third-party assets retain their respective licenses.

---

<div align="center">

**灯还亮着。你的值班还没有结束。**

*The lights are still on. Your shift isn't over yet.*

[NANN-nn / CS423FZ_Wonder4_Group](https://github.com/NANN-nn/CS423FZ_Wonder4_Group) · **最终交付版 / Final Delivery**

</div>
