# 夜尽之前 · Quest 3S 串流版

Windows 电脑运行游戏，通过 Meta Horizon Link 将 OpenXR 双眼画面传给 Quest 3 或 3S，头显和手柄提供追踪。与桌面版共用 `Assets/Resources/Scenes/first.unity` 和同一套值班流程。Unity 版本为 6000.4.10f1。

## 启动

1. 在 Windows 打开 Meta Horizon Link，连接头显。演示时可用 USB 数据线，也可用同一网络上的 Air Link。[Meta 官方连接说明](https://www.meta.com/help/quest/509273027107091/)
2. 在电脑端 Meta 应用的常规设置里，将 Meta 设为当前 OpenXR 运行时。戴上头显，打开 Link 并进入电脑的 VR 环境。
3. 双击构建文件夹里的 `Play-VR.cmd`。也可以在命令行用 `EndOfShift.exe -station-vr` 启动。直接运行 `EndOfShift.exe` 进入普通桌面版。

启动器打开后如果只显示桌面窗口，请先在头显重新进入 Link，确认 Meta 是活动 OpenXR 运行时，再重新启动游戏。

课程 FAQ 中 Quest 3S 属于第 3 类设备。FAQ 未说明 PC 串流是否计入加分，提交前可以向老师确认。

## 头显操作

| 按键 | 操作 |
| --- | --- |
| 左摇杆 | 按头部水平方向移动 |
| 右摇杆左右 | 每次转向 30° |
| 右握键 | 选取并操作物体，或拿取装备 |
| 右扳机 | 点击空间面板、切换监控、使用手持装备 |
| 右手 B | 放下手持物品 |
| 左手 Y | 返回或暂停 |
| 按下左摇杆 | 将当前头部位置设为追踪中心 |

转头查看环境，用右手柄指向要操作的目标。青色小圆环标出可操作的落点，按下时缩小并变亮。气阀按住扳机加压，松开减压。电闸用射线点击可见的接点和拉杆。监控视点固定在座位，头部可以自由转动。墙面参照画保留实际空间尺寸，可以靠近查看。集齐机器人后，手册桌陈列照常出现，五只同时亮眼。结局镜头在空间面板播放。

## 工程及构建

- Unity 的 Windows 构建使用 OpenXR、Touch 控制器配置和单通道实例化立体渲染。需要重建 XR 配置时，运行 `Tools > End of Shift > Configure PC VR`。
- 在 Build Profiles 选 Windows x86-64，使用主场景 `Assets/Resources/Scenes/first.unity`。批处理构建可以将 `EOS_VR_BUILD_OUTPUT` 设为项目外的输出目录，然后用 `-batchmode -nographics -quit -buildTarget Win64 -executeMethod StationVrBuild.BuildWindows` 启动 Unity。该构建入口会生成 `Play-VR.cmd`。

## 真机验收顺序

Windows 构建和 Unity 模拟交互已通过检查。Quest 3／3S 的 Link 连接、双眼画面和实体手柄输入需要接上设备后按下列步骤确认。

1. 进入 Link 后启动游戏，确认双眼画面、头部位置和转动正常。
2. 用扳机通过主菜单和介绍页，用左右摇杆移动、转向，阅读手册并在控制室使用监控。
3. 取下装备并放回或丢下。处理走廊异常，验证气阀的按住和松开、三段电闸旋转与拉杆。确认扫描器随手柄转向。
4. 集齐五只机器人，回到手册桌确认五只实际可见。完成任一结局并从结果面板重新开始。
5. 真机记录帧时间、文字可读性和操作舒适度。编辑器模拟可检查脚本和空间按钮路径，真机验收需要独立记录。

## 交互设计参考

- [Phasmophobia VR Overhaul](https://kineticgames.co.uk/news/phasmophobia-vr-overhaul) 的设备取放方式为右手握键拾取、按键放下提供了参考。
- [Alien: Rogue Incursion 的官方更新](https://survios.com/studio/alien-rogue-incursion-hotfix-1-07/) 讨论手持工具的跟随和重量反馈。本站探测器采用手柄追踪和原有充能声。
- [Resident Evil 4 VR Mode 开发者访谈](https://blog.playstation.com/2023/12/06/resident-evil-4-vr-mode-interview-new-gameplay-features-learnings-from-re-village-and-more/) 展示了既有玩法如何改为手部操作。本站保持设施的冷色金属与琥珀告警色，把生产界面转进空间，故事演出始终保留头部控制。
- 头显连接、运行时和构建配置参考 [Meta Horizon Link](https://www.meta.com/help/quest/509273027107091/) 和 [Unity OpenXR](https://docs.unity3d.com/Packages/com.unity.xr.openxr@1.16/manual/index.html)。
- 手柄射线、命中圆环和近距离抓取参考 [Meta 的射线交互规范](https://developers.meta.com/vr/design/raycasting_usage/) 和 [Unity 的射线视觉反馈](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@2.0/manual/xr-interactor-line-visual.html)。
