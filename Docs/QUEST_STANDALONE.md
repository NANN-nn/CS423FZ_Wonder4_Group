# 夜尽之前 · Quest 独立版

`EndOfShift-Quest.apk` 装在 Meta Quest 3 或 3S 上，从头显应用库启动。画面、输入、音效和游戏逻辑由头显运行，安装完成后可以拔掉电脑连接线。包名为 `com.wonder4.endofshift`。

## 安装与打开

1. 为 Quest 启用开发者模式，用 USB 数据线连接电脑，在头显里允许 USB 调试。[Meta 官方安装说明](https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/)
2. 在 APK 所在目录打开终端，用 Android SDK 的 ADB 确认头显显示为 `device`，然后安装 APK。也可以通过 Meta Quest Developer Hub 的设备管理器安装。

   ```powershell
   adb devices
   adb install -r .\EndOfShift-Quest.apk
   ```

3. 戴上头显，在应用库的 **未知来源 / Unknown Sources** 中打开游戏。也可以从电脑用 `adb shell monkey -p com.wonder4.endofshift 1` 发出启动指令。

## 控制

| 输入 | 操作 |
| --- | --- |
| 转头、探身 | 查看游戏内的空间 |
| 左摇杆 | 移动 |
| 右摇杆左右 | 每次转向 30° |
| 右握键 | 拿取物品、操作设备 |
| 右扳机 | 点击空间面板、切换监控、使用手持装备 |
| 右手 B | 放下手持物品 |
| 左手 Y | 返回或暂停 |
| 按下左摇杆 | 重新居中头部位置 |

青色小圆环标出右手柄的可操作落点。气阀按住扳机加压，松开减压。电闸用射线转动三个接点，再按灯光顺序拉动拉杆。监控使用控制室的实际座位，头部可以自由转动。

## 重新构建

使用 Unity `6000.4.10f1`，安装 Android Build Support、SDK & NDK Tools 和 OpenJDK。切到 Android，使用场景 `Assets/Resources/Scenes/first.unity`。工程配置为 Android ARM64、IL2CPP、Vulkan、OpenXR 双眼渲染，支持 Quest Touch 手柄。需要重设 Android XR 配置时可运行 `Tools > End of Shift > Configure Quest Standalone`。

批处理构建前，将 `EOS_VR_BUILD_OUTPUT` 设为项目外的输出目录，然后用以下参数启动 Unity：

```text
-batchmode -nographics -quit -buildTarget Android -executeMethod StationVrBuild.BuildQuest
```

构建机可通过 `EOS_ANDROID_SDK`、`EOS_ANDROID_NDK`、`EOS_ANDROID_JDK` 指定外部工具。Windows 上建议使用英文路径保存 Android SDK、NDK 和 Gradle 缓存。

已核对 APK 签名、Quest 设备清单、OpenXR 库和 Unity 模拟交互。真机验收时，重点检查主菜单的双眼画面、头部与手柄追踪、监控退出和气阀按住／松开，再从结局页重新开始一轮值班。
