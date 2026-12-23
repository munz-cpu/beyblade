Shader "Flux/Showroom" {
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Background"}
  Pass {
   Cull Off ZWrite Off ZTest Always
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
   V vert(float3 p:POSITION){
    V o;
    o.pos=float4(p.xy*2,UNITY_RAW_FAR_CLIP_VALUE,1);
    o.uv=p.xy*float2(1,_ProjectionParams.x);
    return o;
   }
   float beam(float x,float w){return saturate(1-abs(x)/w);}
   half4 frag(V i):SV_Target{
    float2 p=i.uv*_ScreenParams.xy/min(_ScreenParams.x/1280,_ScreenParams.y/720);
    float2 q=p-float2(198,18);
    float t=_Time.y*.23;
    float3 c=float3(.035,.05,.093);
    c+=float3(.06,.08,.16)*exp(-dot(q,q)/163000);
    float2 l=q-float2(144+28*sin(t),99);
    c+=float3(.02,.24,.27)*exp(-dot(l,l)/59000);
    float2 r=q+float2(117,23);
    c+=float3(.12,.067,.28)*exp(-dot(r,r)/52000);
    // Long exposure light trails follow the inclination of the blade.
    float2 v=float2(q.x*.97-q.y*.24,q.x*.24+q.y*.97);
    v.y*=1.88;
    float d=length(v);
    float a=atan2(v.y,v.x+.0001);
    float w=.5+.5*cos(a*2-t);
    float3 ice=lerp(float3(.49,.41,1),float3(.19,.98,.89),smoothstep(-250,200,q.x));
    float trace=beam(d-319,2.3)*.46+beam(d-332,1.8)*.2+beam(d-384,2)*.18;
    c+=ice*(trace*(.14+.86*w)+.13*beam(d-320,22)*w);
    c+=ice*beam(d-319,3)*pow(w,32)*.65;
    c+=ice*beam(d-367,1.9)*pow(.5+.5*sin(a*3+t*1.6),16)*.64;
    float2 shade=(q+float2(0,177))/float2(145,20);
    c*=1-.69*exp(-dot(shade,shade));
    c=lerp(float3(.041,.057,.10)+.016*saturate(p.y/330+.5),c,smoothstep(-330,-82,p.x));
    c*=1-.36*smoothstep(205,420,abs(p.y));
    c+=(frac(52.982*frac(dot(i.pos.xy,float2(.06711,.005837))))-.5)/185;
    #ifndef UNITY_COLORSPACE_GAMMA
    c=SRGBToLinear(c);
    #endif
    return half4(c,1);
   }
   ENDHLSL
  }
 }
}
