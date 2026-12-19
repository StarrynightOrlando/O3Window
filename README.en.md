# O3Window

[简体中文](README.md) · [日本語](Documentation/JA.md) · [Project page](https://starrynightorlando.github.io/O3Window/)

One picture behind many meshes. Turn a photo or illustration into a window that stays continuous across folds and separate objects in Unity.

**[Download the Unity package](https://github.com/StarrynightOrlando/O3Window/releases/latest)** · [日本語](Documentation/JA.md) · [简体中文](Documentation/ZH.md) · [MIT](LICENSE)

![Three independent folded panels showing the same lighthouse as the camera moves](Documentation/Orbit.gif)

The sun, horizon and lighthouse belong to one virtual plane. Only the three pieces of geometry in front of it are visible. The sample has three different pivots and no mesh UVs. The image is rendered by a single opaque shader pass. No second camera, RenderTexture, runtime scripts or external shader package is needed.

## Try it in a minute

1. Import the full `.unitypackage` into a **Built-in Render Pipeline** project. Or copy `Assets/O3Window` and its folder meta file from this repository.
2. Drag `Assets/O3Window/Samples/Tide.prefab` to an empty scene at the origin. Look towards +Z from (0, 0, -4). Orbit with a perspective camera.
3. To replace the sample, select `Samples/Tide.mat` and drop a picture into **Picture**. All three panels update together. Duplicate the material first if you want to keep the example untouched.

## Put a picture on your own objects

Import a PNG or JPEG as a normal **Default / 2D** texture. Face your meshes in Scene view. Open **Tools → O3Window**, drop the texture from Project into the picture box, then select the mesh objects together in Hierarchy. Pick the material slot and press **Fit & apply**. Only selected objects and that slot are edited. The tool fits a common rectangle to their combined world bounds, using the Scene camera's right and up directions by default. Refit if you change the arrangement or the desired front direction.

The slot's material is replaced, including its original appearance. Try it on a duplicate first. Undo restores the old assignments. New material assets in `Assets/O3WindowMaterials` remain for reuse. To uninstall, restore those slots before removing O3Window and any unused generated materials.

| Anchor | What happens |
| --- | --- |
| World · shared | One material, one stationary picture. Pieces can move independently across the same image. Useful for a wall, moving slats and separated meshes. |
| Move together | Each renderer gets a material with the same frame encoded in its own coordinates. Move or rotate the whole group as a rigid unit. If individual transforms change relative to one another, alignment can drift. |

**Zoom** magnifies the picture. **Depth** is measured in frame heights behind the center. **Pan** offsets the sampled area in image units. **Cover** fills the rectangle and **Contain** preserves the full picture at the fitted plane. Set **Outside picture** to Border instead of Mirror to see the actual edge. **Fold shading** preserves a little shape shading. Set it to zero to compare pixel alignment. The effect uses RGB only. Transparent cutouts and the original material's lighting are not composited.

## Scope of 0.1.0

- Tested in Unity 2022.3.22f1 on Windows D3D11, Built-in pipeline. See [reproduction steps](Tests/README.md). No URP, HDRP or Quest support is claimed.
- This is a view through a moving silhouette onto one flat virtual picture. It cannot reconstruct the hidden sides of objects in a photo. Looking almost along the plane can reveal the picture boundary or mirrored repetitions. Holes between objects remain holes.
- Keep the subjects in front of the virtual picture. World mode is fixed to the scene, including when the avatar walks away. Prefer it for independent motion. Follow mode relies on stable renderer frames. Avoid static batching, mesh combiners, sheared transform chains and independently moving renderer roots in this mode. Refit after merging. Skinned bounds can be larger than the visible mesh.
- Intended for PC experiments, including VRChat authoring. The shader includes stereo setup macros. Headset stereo, VRChat mirrors, avatar upload, runtime optimizers and platform fallback shaders have not been certified. Test your actual avatar in the client. Unity Editor code runs only during authoring.
- If using on clothing, use a separate material slot for the window. There is no automatic conversion of lilToon or Poiyomi materials. This project does not contain avatar or outfit assets.

## From the studio · 星幕 / Starfall

**Avatar** · [しなの（Shinano）1.02](https://booth.pm/ja/items/6106863) by ポンデロニウム研究所　/　**Outfit** · Starfall by Orlando

![Starfall outfit, synchronized wide and detail views of the moving sky](docs/media/starfall.gif)

O3Window grew out of a costume experiment at Orlando. We wanted a band of light to stay continuous when a skirt folded in front of a cape. In the studio test we gave the outer skirt and the cape of **Starfall**, our VRChat outfit, their own material slots and assigned the same O3Window/Photo material to both. The dark ruffles and the waist stayed on their original materials.

Try this with a duplicate outfit first. Select only the intended slots. Hair can also act as a window, but a material that relies on alpha cards will lose its cutout when replaced by this opaque shader.

[Watch the original Starfall cape on YouTube](https://www.youtube.com/watch?v=VUBiSCVAI7Y) · [Orlando on BOOTH](https://orlando.booth.pm/)

The linked film shows Starfall's original panoramic sky shader. This free project uses a flat picture plane. The outfit, avatar, video and promotional star field are separate works and are not distributed with the MIT sample.

![Original Starfall and O3Window demonstration](docs/media/starfall.jpg)

[Showcase credits and image rights](docs/media/README.md)

## Source and permission

[Shader](Assets/O3Window/O3Window.shader) · [Editor tool](Assets/O3Window/Editor/O3WindowPanel.cs) · [Tests](Tests/O3WindowCheck.cs)

Copyright (c) 2026 Orlando Cao. Source, original Tide illustration and sample geometry are distributed under MIT. You may include them in commercial work. Retain the copyright and permission notice when redistributing copies or substantial portions. Your own pictures and third-party assets keep their own terms.
