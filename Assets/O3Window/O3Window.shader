// Copyright (c) 2026 Orlando Cao
// SPDX-License-Identifier: MIT
Shader "O3Window/Photo" {
 Properties {
    [MainTexture][NoScaleOffset] _MainTex ("Picture", 2D) = "white" {}
    _Zoom ("Zoom", Range(0.2,4)) = 1.18
    _Depth ("Depth / frame height", Range(0,3)) = 0.28
    _Pan ("Pan XY", Vector) = (0,0,0,0)
    [Enum(Cover,0,Contain,1)] _Fit ("Fit",Float)=0
    [Enum(Mirror,0,Border,1,Repeat,2)] _Edge ("Outside picture",Float)=0
    _Border ("Border",Color)=(0.018,0.026,0.06,1)
    _Shade ("Fold shading", Range(0,1))=0.18
    [Toggle] _Local ("Follow the renderer",Float)=0
    _Center ("Frame center",Vector)=(0,1,0,0)
    _Right ("Full width vector",Vector)=(2,0,0,0)
    _Up ("Full height vector",Vector)=(0,2,0,0)
 }
 SubShader {
    Tags { "Queue"="Geometry" "RenderType"="Opaque" "DisableBatching"="True" }
    Pass {
        Cull Off
        CGPROGRAM
        #pragma target 3.0
        #pragma vertex vert
        #pragma fragment frag
        #pragma multi_compile_instancing
        #include "UnityCG.cginc"
        sampler2D _MainTex;
        float4 _MainTex_TexelSize, _Center, _Right, _Up, _Pan;
        float _Zoom, _Depth, _Fit, _Edge, _Shade, _Local;
        float4 _Border;
        struct Input {
            float4 vertex:POSITION;
            float3 normal:NORMAL;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };
        struct Varyings {
            float4 pos:SV_POSITION;
            float3 ray:TEXCOORD0;
            float3 origin:TEXCOORD1;
            float3 u:TEXCOORD2;
            float3 v:TEXCOORD3;
            float3 normal:TEXCOORD4;
            UNITY_VERTEX_OUTPUT_STEREO
        };
        Varyings vert(Input a) {
            Varyings o;
            UNITY_SETUP_INSTANCE_ID(a);
            UNITY_INITIALIZE_OUTPUT(Varyings,o);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            float3 world=mul(unity_ObjectToWorld,a.vertex).xyz;
            o.pos=UnityObjectToClipPos(a.vertex);
            float3 C=_Center.xyz,U=_Right.xyz,V=_Up.xyz;
            if (_Local>0.5) {
                C=mul(unity_ObjectToWorld,float4(C,1)).xyz;
                U=mul((float3x3)unity_ObjectToWorld,U);
                V=mul((float3x3)unity_ObjectToWorld,V);
            }
            // Camera-relative coordinates. Each eye has its own ray origin.
            float3 eye=_WorldSpaceCameraPos.xyz;
            o.ray=world-eye;
            o.origin=eye-C;
            if(unity_OrthoParams.w>0.5) {
                o.ray=-UNITY_MATRIX_V[2].xyz;
                o.origin=world-C;
            }
            o.u=U; o.v=V;
            o.normal=UnityObjectToWorldNormal(a.normal);
            return o;
        }
        float4 frag(Varyings i):SV_Target {
            UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
            float width=max(1e-5,length(i.u)),height=max(1e-5,length(i.v));
            float3 U=i.u/width,V=i.v/height;
            float3 N=cross(U,V);
            float norm=length(N);
            if(norm<1e-5) return _Border;
            N/=norm;
            float denom=dot(i.ray,N);
            if(abs(denom)<1e-5) return _Border;
            // The entire group uses one plane. The mesh only limits visibility.
            float side=denom<0?-1:1;
            float t=(side*_Depth*height-dot(i.origin,N))/denom;
            float3 planePoint=i.origin+t*i.ray;
            float2 xy=float2(dot(planePoint,U),dot(planePoint,V));
            float ratio=_MainTex_TexelSize.z/max(1.0,_MainTex_TexelSize.w);
            float H=_Fit<0.5?max(height,width/ratio):min(height,width/ratio);
            float2 uv=xy/(max(H*_Zoom,1e-5)*float2(ratio,1))+.5+_Pan.xy;
            float2 dx=ddx(uv), dy=ddy(uv);
            if(_Edge<.5) uv=1-abs(frac(uv*.5)*2-1);
            else if(_Edge>1.5) uv=frac(uv);
            else if(any(uv<0)||any(uv>1)) return _Border;
            float2 margin=_MainTex_TexelSize.xy*.5;
            float3 rgb=tex2Dgrad(_MainTex,clamp(uv,margin,1-margin),dx,dy).rgb;
            float3 n=i.normal*rsqrt(max(dot(i.normal,i.normal),1e-7));
            float shade=saturate(abs(dot(n,normalize(float3(.42,.62,.82)))));
            return float4(rgb*lerp(1,.28+.72*shade,_Shade),1);
        }
        ENDCG
    }
 }
 FallBack Off
}

