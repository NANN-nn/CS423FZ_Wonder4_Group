# 夜尽之前 · Quest 3 / 3S 独立版 · Standalone

[返回项目首页](../README.md) · [下载 Windows 和 Quest 安装包](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/releases/tag/quest-standalone-v0.1.0) · [独立版安装、手柄操作及 Android 构建](QUEST_STANDALONE.md)

## 直接运行

头显独立运行。将 `EndOfShift-Quest.apk` 安装到已开启开发者模式的头显，在应用库的「未知来源」中打开 **End of Shift**。

课程压缩包中的安装文件位于 `Builds/Quest` 和 `Builds/Windows`。如果要在 Unity 中查看课程项目，直接打开 `EndOfShift-Unity`，从下面的「打开项目」开始。

## 从 GitHub 获取源码

当前分支为 [`quest-standalone`](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/tree/quest-standalone)。安装 Git 和 Git LFS 后运行以下命令，确保大型 Blender 源文件一并下载。

```bash
git lfs install
git clone --branch quest-standalone --single-branch https://github.com/NANN-nn/CS423FZ_Wonder4_Group.git End-of-Shift-Quest
cd End-of-Shift-Quest
git lfs pull
```

## 打开项目

1. 安装 **Unity 6000.4.10f1（Unity 6.4）**，版本以 `ProjectSettings/ProjectVersion.txt` 为准。
2. Unity Hub → 添加／从磁盘添加项目，选择下载的 `End-of-Shift-Quest` 文件夹。
3. 等待资源导入、依赖安装与脚本编译完成。首次打开会生成 Library 缓存。
4. 打开 **`Assets/Resources/Scenes/first.unity`**，点击顶部 **▶ Play**。
5. 点击 **START → CONTINUE**，阅读控制室桌上的员工手册，然后查看监控开始值班。

在 **Settings → Language** 切换英文或简体中文。需要导出 APK 时，先在 Unity Hub 安装 Android Build Support、SDK & NDK Tools 和 OpenJDK，按[独立版构建说明](QUEST_STANDALONE.md#重新构建)导出。

## 故事与游戏流程

你独自值守地下实验设施。三路监控、墙上的正常状态照片、员工手册和前任留下的笔记，帮助你识别逐渐出现的异常。

主要流程：阅读手册 → 查看监控 → 走廊异常物品处理 → 气阀压力调节 → 射击室鬼影 → 电闸修复 → 样本探测与处理 → 返回监控 → 最终控制器作出选择。处理异常后回到监控观察，新异常通常在观察约十秒后出现，伴随短暂警报与灯光、屏幕干扰。探测阶段限时三分钟。

- 气阀：按住增加压力，松开降低压力，在安全区保持稳定，完成三个通道。
- 电闸：旋转三个连接器接通线路，记住彩灯顺序，再按该顺序拉下三个拉杆。
- 发送记录结局：黑影从实验室进入电梯，关门并随电梯离开，危险可能传到外界。
- 封锁设施结局：电梯门始终关闭，鬼留在实验室并朝主角逼近；外界安全，主角仍被困其中。
- 超时失败：播放第一视角被抓镜头。结果采用黑底，实时画面居中，字幕和按钮位于下方。

可选内容包括五个小机器人收集与桌面展示、食物和饮料、音乐播放器及剧情笔记。

## 键鼠操作

| 输入 | 功能 |
| --- | --- |
| WASD | 移动 |
| 鼠标 | 观察 |
| E | 交互、拿取、阅读、进入控制界面 |
| Q | 放下手持物品 |
| 鼠标左键 | 使用枪或探测器、点击界面 |
| 监控箭头 | 切换监控 |
| ESC | 关闭笔记、照片或监控；普通游玩时打开暂停 |
| 解谜界面中的 ESC | 打开暂停，不跳过气阀或电闸流程 |

暂停页通过侧边箭头切换音量页，退出直接退出。笔记底部有返回按钮。结局播放结束后显示重新开始、退出按钮。

## 交付版本改动与素材边界

- 开始和介绍页使用实际控制室的实时场景；介绍页为正面近景。保留屏幕干扰、红灯频闪及轻微椅子晃动。
- 电闸、气阀、暂停／音量及最终选择控制器采用原生 UI 几何、可点击控件和实时文字。
- 书本、便利贴和无格线记录纸使用原生绘制背景，保留双页手册、中英文正文和返回功能。
- 两个结局及失败画面采用场景网格、材质和相机制作的短镜头，结局黑影使用程序网格。
- 射击和超时逼近场景使用三张外部鬼影贴图。[来源清单](https://github.com/lin437359-ux/nightfall-dev-notes/blob/fcba80a00261bc3adf7c2bc5325c47e119ef4e72/%E7%B4%A0%E6%9D%90%E6%B8%85%E5%8D%95.csv)将它们标为 AI 生成。
- 三张旧结局图已移除。停用的菜单和解谜旧图仍有历史资源保留，不应标注为非 AI 制作。此次替换的暂停、最终控制器与纸张旧图已移至本地 Assets 外归档，不纳入本次提交。

素材的原始说明、使用位置及小组对编程分工的更正见[制作记录](ASSET_REGISTER.md#production-credits)。

## 项目结构与交接

| 路径 | 内容 |
| --- | --- |
| `Assets/Resources/Scenes/first.unity` | 主场景 |
| `Assets/scripts/Gameplay/` | 流程、交互、界面、双语、音频和结局 |
| `Assets/Resources/` | 运行时资源、字体、音频与历史素材 |
| `Packages/`、`ProjectSettings/` | Unity 依赖与配置 |
| `ArtSource/` | Blender 源文件、素材来源、制作工具 |
| `Docs/` | 构建、测试、维护与素材记录 |
| `NATIVE_UI_README.md` | 原生 UI 副本的详细改动记录 |

Library、Temp、Logs、本机设置和本地旧图归档不提交。本项目源码不等同于已构建的游戏安装包。

## 验证与编辑器测试

已做 Unity Play 验证：菜单与解谜交互、三种结果镜头、门与鬼影方向、中英文、暂停恢复、音量、按钮射线命中、20 组笔记与语言组合完整显示、两个最终选项触发和重开清理。介绍页做过三屏可见、正面相机检查。未宣称已在所有电脑和分辨率下完成完整通关验收。

| 快捷键（仅编辑器调试） | 内容 |
| --- | --- |
| F3／F4 | 电闸／气阀 |
| F8 | 射击室 |
| F9 | 最终选择（先离开监控） |
| F11 | 五机器人展示 |
| F12 | 鬼影逼近预览 |
| F6 | 异常计时期间触发失败 |
| Ctrl + Alt + 1／2／3 | 发送记录／封锁设施／被抓镜头 |

不同结果建议重新 Play 测试。Editor 制作期验证工具中部分输出路径指向作者本机 F 盘，不影响正常游戏；运行这些导出工具前应修改路径。

## 授权与来源

音频来源见 [`ArtSource/AUDIO_SOURCES.md`](../ArtSource/AUDIO_SOURCES.md)，综合记录见 [`Docs/ASSET_REGISTER.md`](ASSET_REGISTER.md)。字体授权随资源保留。第三方模型、音频和字体分别遵守各自授权；仓库上传不代表为所有素材授予统一再分发许可。
