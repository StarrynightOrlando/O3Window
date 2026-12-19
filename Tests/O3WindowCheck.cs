// Copyright (c) 2026 Orlando Cao
// SPDX-License-Identifier: MIT
// Copy only into Assets/Editor in an empty test project with O3Window installed.
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Orlando.O3Window;
using Object = UnityEngine.Object;

public static class O3WindowCheck
{
    const string Root="Assets/O3Window";
    const string Sample=Root+"/Samples/";
    static string Output;
    static Texture2D art;
    static Camera cam;
    static Shader shader;
    static GameObject frame;
    static Renderer[] parts;
    static int W=1000,H=720;
    static void Require(bool ok,string label)
    {
        if (!ok) throw new Exception("O3TEST FAIL "+label);
        Debug.Log("O3TEST PASS "+label);
    }
    static void Init()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use a disposable batch project.");
        Output=Path.GetFullPath("O3WindowReport");Directory.CreateDirectory(Output);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        art=AssetDatabase.LoadAssetAtPath<Texture2D>(Sample+"Tide.png");
        ShaderUtil.allowAsyncCompilation=false;
        shader=AssetDatabase.LoadAssetAtPath<Shader>(Root+"/O3Window.shader");
        if(shader)foreach(var msg in ShaderUtil.GetShaderMessages(shader))Debug.Log("O3TEST shader "+msg.line+" "+msg.message);
        Debug.Log("O3TEST loaded "+art+" "+shader+" supported="+(shader&&shader.isSupported));
        Require(art&&shader&&shader.isSupported&&!ShaderUtil.ShaderHasError(shader),"shader and illustration");
        cam=new GameObject("Test").AddComponent<Camera>();
        cam.fieldOfView=35;cam.aspect=(float)W/H;cam.nearClipPlane=.03f;cam.farClipPlane=60;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.069f,.105f,.135f);
        cam.allowHDR=false;cam.enabled=false;
        frame=new GameObject("O3Window - Tide");
        parts=new Renderer[3];
    }
    static Mesh Surface(float x0,float x1,float offset,float fold,float z,bool shape=false)
    {
        int n=80;
        var v=new Vector3[2*(n+1)];var tri=new int[n*6];
        for(int i=0;i<=n;i++)
        {
            float x=Mathf.Lerp(x0,x1,(float)i/n);
            float d=z+fold*(Mathf.Sin(7.5f*x)+.22f*Mathf.Cos(16*x));
            float h=shape?1f-.18f*x*x:1f;
            v[2*i]=new Vector3(x-offset,-h,d);
            v[2*i+1]=new Vector3(x-offset,h,d);
            if(i==n)break;
            var k=2*i;
            int[] face={k,k+1,k+2,k+2,k+1,k+3};
            Array.Copy(face,0,tri,6*i,6);
        }
        var m=new Mesh{name="Folded panel"};m.vertices=v;m.triangles=tri;
        m.RecalculateNormals();m.RecalculateBounds();return m;
    }
    static void MakeParts(bool demo)
    {
        for(int k=0;k<3;k++)
        {
            float c=k-1,offset=c*.89f+.15f,gap=demo?.026f:0;
            var mesh=Surface(c-.5f+gap,c+.5f-gap,offset,.12f,0,demo);
            if(demo){
                var path=Sample+"Panel"+k+".asset";
                var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if(existing){EditorUtility.CopySerialized(mesh,existing);EditorUtility.SetDirty(existing);mesh=existing;}
                else AssetDatabase.CreateAsset(mesh,path);
            }
            var o=new GameObject("Panel "+(k+1));o.transform.SetParent(frame.transform,false);
            o.transform.localPosition=Vector3.right*offset;
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=o.AddComponent<MeshRenderer>();
            r.sharedMaterial=AssetDatabase.GetBuiltinExtraResource<Material>("Default-Material.mat");
            parts[k]=r;
        }
    }
    static Color32[] Render(string file,float yaw=0,float pitch=0,float distance=4)
    {
        var center=frame.transform.position;
        cam.transform.position=center+frame.transform.rotation*Quaternion.Euler(pitch,yaw,0)*Vector3.back*distance;
        cam.transform.LookAt(center,frame.transform.up);
        var rt=RenderTexture.GetTemporary(W,H,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB,1);
        var prev=RenderTexture.active;var t=new Texture2D(W,H,TextureFormat.RGB24,false);
        try{
            cam.targetTexture=rt;cam.Render();cam.Render();
            RenderTexture.active=rt;t.ReadPixels(new Rect(0,0,W,H),0,0);t.Apply();
            if(!string.IsNullOrEmpty(file)) File.WriteAllBytes(Path.Combine(Output,file+".png"),t.EncodeToPNG());
            return t.GetPixels32();
        }
        finally{cam.targetTexture=null;RenderTexture.active=prev;RenderTexture.ReleaseTemporary(rt);Object.DestroyImmediate(t);}
    }
    static double Compare(Color32[] a, Color32[] b,string id,bool equal=true,bool allowGap=false)
    {
        long sum=0;int count=0;int max=0;
        for(int j=H/4;j<H*3/4;j++)for(int i=W/4;i<W*3/4;i++)
        {
            int k=j*W+i;var p=a[k];var q=b[k];
            if(allowGap && q.Equals(b[0]))continue;
            int err=Math.Abs(p.r-q.r)+Math.Abs(p.g-q.g)+Math.Abs(p.b-q.b);
            sum+=err;max=Math.Max(max,err);count++;
        }
        if(allowGap) Require(count>W*H*.245f,"at least 98% coverage in the test crop");
        double mean=(double)sum/(3*count);
        Require(equal?mean<.1:mean>2,id+" pixels="+count+" mean="+mean.ToString("F4")+" peakRGB="+max);
        return mean;
    }
    static void Show(bool active){foreach(var p in parts)p.enabled=active;}
    static void Test()
    {
        MakeParts(false);
        var original=parts.Select(p=>p.sharedMaterial).ToArray();
        var fit=ProjectorSetup.Fit(parts,Vector3.right,Vector3.up);
        const string folder="Assets/TestOutput";
        if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets","TestOutput");
        Material shared=ProjectorSetup.Apply(parts,art,fit,false,0,folder)[0];
        Require(parts.All(p=>p.sharedMaterial==shared),"one material across three independent pivots");
        Undo.PerformUndo();
        Require(parts.Select(p=>p.sharedMaterial).SequenceEqual(original),"undo restores original slots");
        Undo.PerformRedo();
        Require(parts.All(p=>p.sharedMaterial==shared),"redo");
        shared.SetFloat("_Shade",0);shared.SetFloat("_Zoom",1.31f);shared.SetFloat("_Depth",.33f);
        var plane=new GameObject("Reference");
        plane.AddComponent<MeshFilter>().sharedMesh=Surface(-2,2,0,0,0);
        var flat=plane.AddComponent<MeshRenderer>();flat.sharedMaterial=shared;
        Show(false);var reference=Render("flat");
        Require(reference.Select(c=>c.r).Distinct().Count()>65,"nonblank colors");
        var oblique=Render(null,27,11);
        flat.enabled=false;Show(true);var drape=Render("aligned");
        Compare(reference,drape,"flat / curved split");
        Compare(oblique,Render("side",27,11),"off axis");
        Compare(drape,Render(null,28),"view angle changes photo",false);
        cam.orthographic=true;cam.orthographicSize=1.25f;
        var ortho=Render(null,12);Show(false);flat.enabled=true;
        Compare(ortho,Render(null,12),"orthographic");
        cam.orthographic=false;flat.enabled=false;Show(true);
        foreach(var p in parts)p.transform.position+=new Vector3(0,0,.12f*(p.transform.GetSiblingIndex()-1));
        Compare(reference,Render("depth"),"different depths",true,true);
        foreach(var p in parts)p.transform.position=new Vector3(p.transform.position.x,0,0);
        var joined=ProjectorSetup.Apply(parts,art,fit,true,0,folder);
        foreach(var m in joined){m.SetFloat("_Shade",0);m.SetFloat("_Zoom",1.31f);m.SetFloat("_Depth",.33f);}
        frame.transform.position=new Vector3(5,2,3);frame.transform.rotation=Quaternion.Euler(12,37,-6);
        Compare(reference,Render("follow"),"rigid group transform");
        frame.transform.position=Vector3.zero;frame.transform.rotation=Quaternion.identity;Show(false);
        var sk=new GameObject("Rig");var skin=sk.AddComponent<SkinnedMeshRenderer>();
        var bone=new GameObject("bone").transform;bone.SetParent(sk.transform,false);
        var surface=Surface(-2,2,0,.06f,0);
        surface.bindposes=new[]{Matrix4x4.identity};surface.boneWeights=surface.vertices.Select(v=>new BoneWeight{boneIndex0=0,weight0=1}).ToArray();
        skin.bones=new[]{bone};skin.rootBone=sk.transform;skin.sharedMesh=surface;skin.sharedMaterial=shared;
        skin.updateWhenOffscreen=true;bone.localRotation=Quaternion.Euler(5,12,0);
        Compare(reference,Render("skinned"),"skinned world aperture");
        sk.SetActive(false);
        Require(!ShaderUtil.ShaderHasError(shader),"no shader errors");
    }
    public static void Build()
    {
        Init();MakeParts(true);
        var m=new Material(shader){name="Tide"};
        ProjectorSetup.Configure(m,art,ProjectorSetup.Fit(parts,Vector3.right,Vector3.up));
        m.SetVector("_Pan",new Vector4(.057f,0,0,0));m.SetFloat("_Zoom",1.18f);m.SetFloat("_Depth",.31f);
        var saved=AssetDatabase.LoadAssetAtPath<Material>(Sample+"Tide.mat");
        if(saved){EditorUtility.CopySerialized(m,saved);EditorUtility.SetDirty(saved);m=saved;}
        else AssetDatabase.CreateAsset(m,Sample+"Tide.mat");
        foreach(var p in parts)p.sharedMaterial=m;
        PrefabUtility.SaveAsPrefabAsset(frame,Sample+"Tide.prefab");
        AssetDatabase.SaveAssets();
        Render("front");Render("left",-25,6);Render("right",25,6);
        Object.DestroyImmediate(frame);
        frame=new GameObject("Tests");
        Test();
        AssetDatabase.ExportPackage(Root,Path.Combine(Output,"O3Window.unitypackage"),ExportPackageOptions.Recurse);
        Debug.Log("O3TEST built");
    }
    public static void Orbit()
    {
        Init();
        W=800;H=576;
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Sample+"Tide.prefab"));
        Require(model && model.GetComponentsInChildren<MeshRenderer>().Length==3,"three apertures");
        for(int i=0; i<108; i++)
        {
            float t=i*2*Mathf.PI/108;
            Render("view"+i.ToString("000"),34*Mathf.Sin(t),8*Mathf.Sin(2*t),4.15f);
        }
        Debug.Log("O3TEST orbit complete");
    }
    public static void Clean()
    {
        Init();
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Sample+"Tide.prefab");
        Require(prefab&&prefab.GetComponentsInChildren<MeshRenderer>().Length==3,"reimported prefab");
        var model=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
        var all=model.GetComponentsInChildren<Renderer>();
        Require(all.All(p=>p.sharedMaterial&&p.sharedMaterial.mainTexture==art&&p.sharedMaterial.shader==shader),"material links");
        Render("imported");Object.DestroyImmediate(model);
        Test();
        Debug.Log("O3TEST clean complete");
    }
}

