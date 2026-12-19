# O3Window

[简体中文](Documentation/ZH.md)　·　[日本語](Documentation/JA.md)　·　[English](README.en.md)　·　[自动选择语言的演示页](https://starrynightorlando.github.io/O3Window/)

一张图片，几块形状不同的物体。把它们放在一起，像透过几扇窗看同一片风景。

![绯红到亮蓝的星云横穿三块独立曲面](docs/media/window.jpg)

**[下载 Unity 包](https://github.com/StarrynightOrlando/O3Window/releases/download/v0.1.0/O3Window-0.1.0.unitypackage)**　·　[完整 ZIP 与校验值](https://github.com/StarrynightOrlando/O3Window/releases/tag/v0.1.0)　·　[使用说明](Documentation/ZH.md)　·　[MIT](LICENSE)

## 换一张自己的照片

完整导入后，把 `Assets/O3Window/Samples/Tide.prefab` 放在场景原点。从 (0, 0, -4) 朝 +Z 看。选中同目录的 `Tide.mat`，把自己的照片从 Project 拖到 **Picture**。三块曲面会一起换图。

![Unity 实拍，灯塔从一扇窗移向另一扇，海平线跨过褶皱](Documentation/Orbit.gif)

看灯塔经过两块面板之间的空隙。三块网格的中心点不同，也没有 UV。它们共用同一张虚拟画面，彼此之间真正空着的地方仍然透底。

## 用在自己的模型上

1. 把 PNG 或 JPEG 导入 Unity。在场景视图中正对物体，打开 **Tools → O3Window**，选择简体中文。
2. 拖入图片，在层级里同时选中需要换图的网格物体。
3. 核对材质槽，点击 **对齐并应用**。原材质会被替换，建议先在副本上试。Ctrl+Z 可以恢复原指派。

| 想要的效果 | 定位方式 |
| --- | --- |
| 多块物体各自移动，透出同一张静止的画 | 世界固定。画面留在原位，适合独立移动的物体。 |
| 把一组物体当作整体搬动或旋转 | 整体跟随。单独改变相对位置或根骨骼后可能需要重新对齐。 |

## 衣装试拍 · 星幕

**展示底模**　[しなの（Shinano）1.02](https://booth.pm/ja/items/6106863)　/　ポンデロニウム研究所　　**衣装**　星幕 / Starfall　·　Orlando

![星幕试装，左侧为全身，右侧为同机位的裙摆与披风近景](docs/media/starfall.gif)

左边是 Orlando 的《星幕》原版，右边是 O3Window 试装。我们给裙面单独分了材质槽，让裙摆和身后的披风共用一片星云。束腰、金属链和黑色花边保留原材质。

![星幕原版与披风、裙面共用星空的改装版](docs/media/starfall.jpg)

![星空裙独立展示与全身搭配近景](docs/media/skirt.jpg)

同一张图也能用在头发上。从左到右是原发色、只换后发和整头换色。当前版本是双面不透明着色器，依赖透明发片的发型会失去原来的镂空和描边。

![信浓原发色、星空后发与全头星空](docs/media/hair.jpg)

[观看《星幕》原版披风环绕视频](https://www.youtube.com/watch?v=VUBiSCVAI7Y)　·　[Orlando 的 BOOTH 店铺](https://orlando.booth.pm/)　·　[展示素材署名](docs/media/README.md)

视频里原版披风用的是衣装专用全景着色器。O3Window 0.1.0 展示的是一张平面图片。示例附带灯塔插画，星云、衣装和[信浓素体](https://booth.pm/ja/items/6106863)仅作展示。

## 使用范围

Windows PC，Unity 2022.3.22f1，内置渲染管线，Direct3D 11。无需第二台相机、RenderTexture 或运行时脚本。暂不支持 URP、HDRP 和 Quest 独立版。尚未完成 VRChat 客户端、头显、镜面及各类优化插件的实测。

[着色器](Assets/O3Window/O3Window.shader)　·　[编辑器工具](Assets/O3Window/Editor/O3WindowPanel.cs)　·　[测试方法](Tests/README.md)

© 2026 Orlando Cao。源码、灯塔插画及示例模型以 MIT 许可发布，允许商用、修改与再分发。请保留版权与许可声明。宣传截图及其展示的作品另见[素材说明](docs/media/README.md)。
