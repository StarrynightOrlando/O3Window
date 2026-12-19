// Copyright (c) 2026 Orlando Cao
// SPDX-License-Identifier: MIT
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Orlando.O3Window
{
    public static class ProjectorSetup
    {
        // The basis is fixed at fit time. Do not rebuild it from a deformed normal.
        public struct Frame
        {
            public Vector3 center, width, height;
        }

        public static Frame Fit(Renderer[] group, Vector3 right, Vector3 up)
        {
            if (group == null || group.Length == 0) throw new ArgumentException("Empty selection");
            right.Normalize();
            up = Vector3.ProjectOnPlane(up, right).normalized;
            var forward = Vector3.Cross(right, up);
            if (forward.sqrMagnitude < .99f) throw new ArgumentException("Degenerate projection frame");
            var min = Vector3.positiveInfinity;
            var max = Vector3.negativeInfinity;
            foreach (var r in group)
            {
                var b = r.bounds;
                for (int k = 0; k < 8; ++k)
                {
                    Vector3 p = b.center + Vector3.Scale(b.extents, new Vector3(
                        (k&1)==0 ? -1:1, (k&2)==0 ? -1:1, (k&4)==0 ? -1:1));
                    var v = new Vector3(Vector3.Dot(p,right),Vector3.Dot(p,up),Vector3.Dot(p,forward));
                    min = Vector3.Min(min,v);
                    max = Vector3.Max(max,v);
                }
            }
            var mid = (min + max) * .5f;
            return new Frame {
                center = right * mid.x + up * mid.y + forward * mid.z,
                width = right * Mathf.Max(.001f, max.x - min.x),
                height = up * Mathf.Max(.001f, max.y - min.y)
            };
        }

        public static void Configure(Material m, Texture2D picture, Frame f, Renderer follow = null)
        {
            var inv = follow ? follow.worldToLocalMatrix : Matrix4x4.identity;
            m.SetTexture("_MainTex", picture);
            m.SetVector("_Center", inv.MultiplyPoint3x4(f.center));
            m.SetVector("_Right", inv.MultiplyVector(f.width));
            m.SetVector("_Up", inv.MultiplyVector(f.height));
            m.SetFloat("_Local", follow ? 1 : 0);
        }

        public static Material[] Apply(Renderer[] renderers, Texture2D image, Frame frame,
                                       bool follow, int slot, string folder)
        {
            var shader = Shader.Find("O3Window/Photo");
            if (!shader || !image || !AssetDatabase.Contains(image))
                throw new ArgumentException("Select an imported picture and install O3Window/Photo.");
            if (!AssetDatabase.IsValidFolder(folder) || !folder.StartsWith("Assets/"))
                throw new ArgumentException("Choose a folder under Assets.");
            if (renderers == null || renderers.Length == 0 || renderers.Any(r =>
                !r || EditorUtility.IsPersistent(r) || !r.gameObject.scene.IsValid() ||
                !(r is MeshRenderer || r is SkinnedMeshRenderer) || slot < 0 ||
                slot >= r.sharedMaterials.Length || (follow && Mathf.Abs(r.localToWorldMatrix.determinant)<1e-10f)))
                throw new ArgumentException("Check scene renderers, material slots and scale.");

            Undo.IncrementCurrentGroup();
            int undo = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply O3Window");
            var made = new List<Material>();
            try
            {
                foreach (var r in renderers)
                {
                    if (follow || made.Count == 0)
                    {
                        var m = new Material(shader);
                        Configure(m, image, frame, follow ? r : null);
                        var path = AssetDatabase.GenerateUniqueAssetPath(folder + "/O3Window.mat");
                        AssetDatabase.CreateAsset(m, path);
                        made.Add(m);
                    }
                    Undo.RecordObject(r, "Apply O3Window");
                    var slots = r.sharedMaterials;
                    slots[slot] = made[made.Count-1];
                    r.sharedMaterials = slots;
                    if (PrefabUtility.IsPartOfPrefabInstance(r))
                        PrefabUtility.RecordPrefabInstancePropertyModifications(r);
                }
                Undo.FlushUndoRecordObjects();
                Undo.CollapseUndoOperations(undo);
                AssetDatabase.SaveAssets();
                return made.ToArray();
            }
            catch
            {
                Undo.RevertAllDownToGroup(undo);
                throw;
            }
        }
    }

    public sealed class O3WindowPanel : EditorWindow
    {
        [SerializeField] Texture2D image;
        [SerializeField] bool follow;
        [SerializeField] int slot;
        [SerializeField] int axis;
        [SerializeField] int lang;
        string note;
        string T(string en,string ja,string zh) => lang==2 ? zh : lang==1 ? ja : en;

        [MenuItem("Tools/O3Window")]
        public static void ShowPanel()
        {
            var p = GetWindow<O3WindowPanel>("O3Window");
            p.minSize = new Vector2(320,460);
            if (Selection.activeObject is Texture2D t) p.image = t;
        }

        void OnSelectionChange() { Repaint(); }

        void OnGUI()
        {
            GUILayout.Space(10);
            GUILayout.Label("O3Window    /    Orlando Cao", EditorStyles.boldLabel);
            lang = GUILayout.Toolbar(lang,new[]{"English","日本語","简体中文"});
            GUILayout.Space(10);
            EditorGUILayout.LabelField(T("1   Drop a picture from Project","1   Project から画像をドロップ","1   从 Project 拖入一张图片"),EditorStyles.boldLabel);
            var box=GUILayoutUtility.GetRect(120,126,GUILayout.ExpandWidth(true));
            image = (Texture2D)EditorGUI.ObjectField(box,image,typeof(Texture2D),false);
            GUILayout.Space(8);
            var selected = Selection.gameObjects.Where(g=>g.scene.IsValid()&&!EditorUtility.IsPersistent(g))
                .SelectMany(g=>g.GetComponents<Renderer>())
                .Where(r=>r is MeshRenderer || r is SkinnedMeshRenderer).Distinct().ToArray();
            EditorGUILayout.LabelField(T("2   Select mesh objects in Hierarchy","2   メッシュを複数選択できます","2   在层级中选中一个或多个网格物体"),EditorStyles.boldLabel);
            if (selected.Length==0)
                EditorGUILayout.HelpBox(T("Select the mesh objects themselves. Children are never changed automatically.",
                    "メッシュ本体を選択。子は自動選択されません。","请选择挂有渲染器的物体本身，子物体不会自动加入。"),MessageType.Info);
            else EditorGUILayout.LabelField(T("Selected","選択中","已选")+"   "+selected.Length+"    "+string.Join(", ",selected.Take(3).Select(r=>r.name)));
            var count=selected.Length==0?0:selected.Min(r=>r.sharedMaterials.Length);
            slot = Mathf.Clamp(slot,0,Math.Max(0,count-1));
            if(count>0)
            {
                var names=selected[0].sharedMaterials;
                slot=EditorGUILayout.Popup(T("Slot on each mesh","各素材スロット","各物体材质槽"),slot,
                    Enumerable.Range(0,count).Select(i=>i+"   "+(names[i]?names[i].name:"—")).ToArray());
            }
            axis=EditorGUILayout.Popup(T("Picture faces","正面","画面朝向"),axis,
                new[]{T("Scene view","シーンビュー","场景视图"),"−Z","+Z","+X","−X","+Y"});
            follow=EditorGUILayout.Popup(T("Anchor","基準","定位方式"),follow?1:0,
                new[]{T("World · shared","ワールド固定","世界固定 · 共享"),T("Move together","一緒に移動","整体跟随")})==1;
            EditorGUILayout.HelpBox(follow?T("Keep the renderers together. Separate transforms get separate materials.",
                "一緒に動かしてください。メッシュごとに専用の材質を作ります。","每个渲染器生成独立材质。整体移动可对齐，单独移动会改变对齐。"):
                T("One shared material. The image stays in place when objects move.","共通の材質を作成。画像は空間に固定されます。","共用一个材质。物体移动时，图像留在原位。"),MessageType.None);
            using(new EditorGUI.DisabledScope(!image||count==0))
            if(GUILayout.Button(T("Fit & apply","合わせて適用","对齐并应用"),GUILayout.Height(35)))
            {
                try
                {
                    var cam=SceneView.lastActiveSceneView ? SceneView.lastActiveSceneView.camera : null;
                    var rot = axis==0 && cam ? cam.transform.rotation :
                        Quaternion.Euler(axis==5?90:0,axis==2?180:axis==3?-90:axis==4?90:0,0);
                    var frame=ProjectorSetup.Fit(selected,rot*Vector3.right,rot*Vector3.up);
                    const string dir="Assets/O3WindowMaterials";
                    if(!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets","O3WindowMaterials");
                    var made=ProjectorSetup.Apply(selected,image,frame,follow,slot,dir);
                    note=AssetDatabase.GetAssetPath(made[0])+"   × "+made.Length;
                    EditorGUIUtility.PingObject(made[0]);
                    SceneView.RepaintAll();
                }
                catch(Exception ex){note=ex.Message;}
            }
            if(!string.IsNullOrEmpty(note))EditorGUILayout.HelpBox(note,MessageType.Info);
        }
    }
}
