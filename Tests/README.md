# Reproduce the render checks

Use a new, disposable Built-in pipeline project with a graphics device. Tested with Unity 2022.3.22f1, Windows, D3D11. Do not use -nographics. The checks create materials in Assets/TestOutput and reports in O3WindowReport.

1. Import the release unitypackage and let Unity finish compiling. Close Unity.
2. Copy O3WindowCheck.cs into Assets/Editor/ in that project.
3. Run Unity from PowerShell using your actual paths.

```powershell
& $Unity -batchmode -quit -force-d3d11 -projectPath $Project -executeMethod O3WindowCheck.Clean -logFile "$Project/clean.log"
```

Check for O3TEST clean complete and no O3TEST FAIL. For the turntable use O3WindowCheck.Orbit instead. O3WindowCheck.Build regenerates the example meshes, material and prefab, then exports Assets/O3Window to O3WindowReport/O3Window.unitypackage. Only run Build in a disposable copy. The Tests directory is excluded from the exported package.

The checks compare a flat reference to three UV-less folded panels with different pivots. In the central 500 × 360 region, shading is disabled and the mean absolute RGB error must be below 0.1 on an 8-bit scale. A second test offsets the panels in depth, excludes clear background and requires at least 98% coverage. Other checks cover visibly changing camera angles, orthographic projection, a moving rigid group, one skinned world-space aperture, assignment undo/redo and missing sample references.

These checks do not validate a VR headset, a particular avatar or a VRChat world.
