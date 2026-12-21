# Asset and reference register

This register connects the runtime content to editable sources and external credits.
It records known origins; it does not assign unverified authorship to supplied files.

| Asset family | Source and runtime location | Use and reference |
| --- | --- | --- |
| Station and equipment | `Assets/Resources/ZeroHourAssets/Models/ZH_ENV_*`, `ZH_SCENE_*`; historical Blender V9 source documented in `ZeroHourAssets/使用说明.md` | Modular underground station. Model names, source-object mapping, dimensions and triangle counts: `ZeroHourAssets/模型清单.csv`. |
| Twelve prop collections | `ArtSource/Props_v1/ZeroDuty_Props_v1.blend`, `build_props.py`; `Assets/Resources/ZeroHourAssets/Props_v1` | Editable frames, open/closed books, clipboard, papers, food and robot; FBX export plus material manifest. |
| Reference photographs | `ArtSource/Props_v1/Textures/CAM_*_Normal.png` | Saved Unity normal-state camera captures; static textures on wall props. |
| Ghost sources | `ArtSource/GhostSpirit/Ghost Spirit Shader.blend`, `render_frames.py`; `Resources/GhostSpirit`, `Resources/GhostShadow` | Supplied Blender source plus rendered frames; current runtime uses shadow pose cutouts. No public origin URL is recorded for the supplied Blender file. |
| Menu and UI | `NativeMenuAtmosphere`, `NativeInterfaceParts`, `NativePanelGraphic`, `NativePaperGraphic`, `PuzzlePanelSkin` | Current delivery uses a live control-room camera and native geometry for panels, buttons and paper. Replaced PauseUI/FinalChoiceUI/NoteUI images are archived locally outside Assets. Old StartMenu/PuzzleUI images remain as unused historical assets. |
| Result presentation | `NativeEndingFilm`, `NativeShadowActor`, `ShiftEndingScreen` | Real-time scene films with a procedural mesh shadow. Old AI result images in `Resources/EndingArt` remain unused historical assets. |
| README screenshots | `Docs/media` | Actual Unity captures of the delivery version, copied from local QA outputs. No new AI illustrations were generated for the README. |
| Background music and environment recordings | `Resources/Monitor/Audio/Music/MUS_*.ogg`, `Enviroment/ENV_*.ogg` | Existing project audio. Active bed: `MUS_Explore.ogg`. No composer or public source URL is stored in the current source ledger. |
| User-supplied clips | `Player_04_UserMusic.wav`, `SFX_AnomalyAlarm_User.wav`, `SFX_MusicButton_User.wav` | Supplied as `10月15日.wav`, `10月12日.wav`, `10月12日(1).wav`; see `ArtSource/AUDIO_SOURCES.md`. |
| Interaction recordings | `SFX_FoodChew_CC0.mp3`, `SFX_DrinkSip_CC0.mp3`, `SFX_GhostHit_CC0.mp3` | Freesound source pages linked below; project records identify these as CC0 recordings. |
| Generated sounds | `ShiftInteractionSounds.cs`, `ArtSource/Audio/*.py` | Runtime tones/impacts, tension bed, leak loop, player sketches and final flicker; retain generation scripts. |
| Fonts | `Resources/StartMenu/Fonts`, `Resources/NoteFonts`, `Resources/Localization` | Rajdhani, Patrick Hand, Kalam and Noto Sans SC; retain the bundled OFL files and font-source notes. |
| Runtime code and engine packages | `Assets/scripts`, `Packages/manifest.json`, `packages-lock.json` | Project gameplay implementation and versioned Unity package dependencies; engine/package API documentation below. |

## Public references

- Project repository: https://github.com/NANN-nn/CS423FZ_Wonder4_Group
- Unity 6.4 manual: https://docs.unity3d.com/6000.4/Documentation/Manual/index.html
- URP: https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.4/manual/index.html
- Input System: https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/index.html
- Cinemachine: https://docs.unity3d.com/Packages/com.unity.cinemachine@3.1/manual/index.html
- Blender manual: https://docs.blender.org/manual/en/latest/
- Git LFS: https://docs.github.com/en/repositories/working-with-files/managing-large-files/about-git-large-file-storage
- Eating a cracker, Rudmer_Rotteveel: https://freesound.org/people/Rudmer_Rotteveel/sounds/364924/
- Drink and gulp, AndersHolm: https://freesound.org/people/AndersHolm/sounds/411219/
- Short Sci fi Whoosh and Impact, doudar41: https://freesound.org/people/doudar41/sounds/728520/
- Rajdhani: https://github.com/google/fonts/tree/main/ofl/rajdhani
- Patrick Hand: https://github.com/google/fonts/tree/main/ofl/patrickhand
- Kalam: https://github.com/google/fonts/tree/main/ofl/kalam
- Noto CJK: https://github.com/notofonts/noto-cjk

Supplied recordings are cited by local filename rather than an invented music link.
Adding a later verified composer/source should update both this register and the report.

## Production credits

**Gameplay and VR.** Wonder4 credits Sitong Wu with Unity gameplay programming and Quest adaptation. The team reports that the description of programming assistance in the [earlier delivery guide](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/001c6397f9eb1abbbbea7c72cd8942b577020ba3/Docs/DELIVERY_GUIDE.md#L69) was incorrect. This correction concerns the programming credit only.

**[14] In-game ghost.** The three [ghost poses](../Assets/Resources/GhostShadow) match the files in the [lin437359-ux source inventory](https://github.com/lin437359-ux/nightfall-dev-notes/blob/fcba80a00261bc3adf7c2bc5325c47e119ef4e72/%E7%B4%A0%E6%9D%90%E6%B8%85%E5%8D%95.csv). The [delivery guide](DELIVERY_GUIDE.md#交付版本改动与素材边界) records their production method. `RenderedGhostBillboard` selects a pose for the shooting and approach sequences. The ending uses a separate mesh.

**[21] Corridor photograph.** Wonder4 credits a team member with modelling and rendering the figure. The [original texture notes](../Assets/Resources/ZeroHourAssets/照片贴图生成说明.md) describe the image editing step. The material [M062](../Assets/Resources/ZeroHourAssets/Materials/M062.mat) uses `T007.png`.

**分工与来源**

- Wonder4 将 Unity 玩法编程及 Quest 适配署名为 Sitong Wu，并更正了[早期指南](https://github.com/NANN-nn/CS423FZ_Wonder4_Group/blob/001c6397f9eb1abbbbea7c72cd8942b577020ba3/Docs/DELIVERY_GUIDE.md#L69)中关于编程辅助的表述。
- 射击和逼近场景使用的三张鬼影贴图见原作者的[素材清单](https://github.com/lin437359-ux/nightfall-dev-notes/blob/fcba80a00261bc3adf7c2bc5325c47e119ef4e72/%E7%B4%A0%E6%9D%90%E6%B8%85%E5%8D%95.csv)。
- 据小组说明，走廊照片中的人物建模和渲染由组员负责，贴图处理步骤见[原始说明](../Assets/Resources/ZeroHourAssets/照片贴图生成说明.md)。第三方资源沿用各自许可。
