Shader "Flux/Studio" {
 Properties {
  [HideInInspector] _Backdrop("Backdrop",Float)=0
  _Tint("Polymer dye",Color)=(.8,.05,.01,1)
  _Dye("Override",Color)=(0,0,0,0)
  _Trim("Trim",Color)=(1,.76,.38,1)
  _Pattern("Pattern",Float)=0
  _Surface("Surface",Float)=0
  _Particles("Particle tint",Float)=0
  _Finish("Mode (0 composite, 1 crystal, 2 light, 3 motion)",Float)=0
  _Write("Depth",Float)=1
  _Grain("Brushing",Range(0,1))=.42
  _Polish("Clearcoat",Range(0,2))=1
 }
 SubShader {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
  Pass {
   Cull Off
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite [_Write]
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
   CBUFFER_START(UnityPerMaterial)
   float4 _Tint,_Dye,_Trim;
   float _Pattern,_Surface,_Particles;
   float _Finish,_Grain,_Polish,_Backdrop;
   CBUFFER_END
   #include "Court.hlsl"
   float _VenuePreview;
   #include "Backdrop.hlsl"
   float4 _FluxContact;
   float4 _FluxRival;
   float contact(float2 p,float4 center){
    float2 d=p-center.xy;
    float soft=exp(-dot(d,d)*2.65)*.48;
    float core=exp(-dot(d,d)*26)*.43;
    return 1-(soft+core)*center.w;
   }
   struct Out {float4 h:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float3 obj:TEXCOORD2;float code:TEXCOORD3;float4 tint:COLOR;};
   Out vert(float3 p:POSITION,float3 n:NORMAL,float2 uv:TEXCOORD0,float4 tint:COLOR){
    Out o;o.tint=tint;o.obj=p;o.p=TransformObjectToWorld(p);o.h=TransformWorldToHClip(o.p);
    o.n=TransformObjectToWorldNormal(n);o.code=uv.x*16;return o;
   }
   float hash(float2 st){
    float3 q=frac(st.xyx*float3(.1031,.103,.0973));
    q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
   }
   float stripe(float a,float w,float blur){return 1-smoothstep(w,w+blur,abs(a));}
   float3 studio(float3 r,float3 p,float rough){
    float3 ray=normalize(r+p*.22);
    float3 env=lerp(float3(.007,.012,.023),float3(.44,.56,.72),smoothstep(-.34,.7,ray.y));
    env+=float3(.65,.8,1.07)*stripe(ray.x-.38*ray.z-.45,.048,.06)*smoothstep(-.75,.04,ray.y);
    env+=float3(.96,.81,.62)*stripe(ray.y+.44,.022,.078);
    env*=1-.72*stripe(ray.x+.17,.1,.11);
    float wide=rough*.22+.02;
    float key=stripe(ray.x+.48*ray.z+.54,.115,wide)*smoothstep(-.3,.3,ray.y);
    float rim=stripe(ray.z-.51,.046,wide)*smoothstep(-.25,.21,ray.y);
    float soft=stripe(ray.x-.58,.21,wide)*smoothstep(.1,.5,ray.y);
    env+=key*float3(1.88,2,2.16)+rim*float3(1.26,1.58,2)+soft*float3(1.03,.89,.71);
    env*=1-.83*stripe(ray.z+.27,.091,wide);
    return env;
   }
   half4 frag(Out i):SV_Target{
    if(_Finish>1.5)return _Particles>.5?i.tint*float4(1.65,1.65,1.65,1):_Tint;
    int id=(int)floor(i.code);
    if(_Backdrop>.5)return half4(scenery(i.p,normalize(i.n),id),1);
    float3 v=normalize(GetCameraPositionWS()-i.p),n=normalize(i.n);
    if(dot(v,n)<0)n=-n;
    float3 p=i.obj;
    float radius=length(p.xz);
    float edge=pow(1-saturate(dot(n,v)),4);
    Light sun=GetMainLight();
    float3 l=normalize(sun.direction);
    float3 light=.21+sun.color*.45*saturate(dot(n,l))+.26*saturate(dot(n,normalize(float3(-.6,.6,-.5))));
    float spec=pow(saturate(dot(n,normalize(l+v))), 90);
    float3 dir=reflect(-v,n);
    float3 local=p*(radius>2?.21:1.72);
    float3 env=studio(dir,local,.23);
    float3 dye=_Dye.a>.5?_Dye.rgb:_Tint.rgb;
    float2 plane=p.xz;
    float decal=0;
    if(_Pattern>.5){
     float polar=atan2(plane.y,plane.x+.000001);
     if(_Pattern<1.5)decal=step(.65,frac((plane.x+plane.y*.55)*10));
     else if(_Pattern<2.5)decal=frac((floor(plane.x*15)+floor(plane.y*15))*.5)*2;
     else if(_Pattern<3.5)decal=step(.37,sin(8*polar+sin(radius*18)*2+radius*9));
     else decal=step(.64,frac(radius*12));
     dye=lerp(dye,_Trim.rgb,decal*.92);
    }
    if(_Finish>.5){
     float thick=1-saturate(dot(v,n));
     float3 transmission=lerp(dye*dye*.47,dye*1.19,saturate(.22+dot(-v,l)*.37+n.y*.49));
     float3 clear=transmission+env*(.136+edge*.82)*_Polish+spec*.92;
     return half4(clear,saturate(_Tint.a+thick*.17+edge*.23+spec*.42));
    }
    float3 c=0;
    if(id==0||id==2){
     float2 uv=float2(dot(p,float3(1,.22,.31)),dot(p,float3(-.31,.78,1)));
     float band=(radius+p.y*.36)*1480;
     float brush=(hash(float2(floor(band),2))-.5)/(1+fwidth(band)*.39);
     float scars=step(.976,hash(floor(uv*float2(11,830))))*saturate(1-fwidth(uv.y)*128);
     float3 metal=id==2?float3(1,.53,.117):float3(.74,.81,.91);
     if(_Dye.a>.5){
      if(id==2)metal=_Trim.rgb;
      else if(_Surface>2.5)metal=lerp(metal,dye,.77);
      else if(_Surface>1.5)metal=float3(.96,.97,1);
      else if(_Surface>.5)metal=float3(.43,.49,.55);
      if(id==0)metal=lerp(metal,_Trim.rgb,decal*.59);
     }
     float3 reflected=GlossyEnvironmentReflection(dir,i.p,.23,1,GetNormalizedScreenSpaceUV(i.h));
     c=metal*(light*.064+env*.82*_Polish+reflected*.075+spec*1.5);
     if(_Surface>.5&&_Surface<1.5)c=lerp(c,metal*light,.68);
     c*=1+_Grain*(brush*.6-scars*.47);
     c+=edge*.23;
    }else if(id==7){
     float r=radius;
     float grad=.68+.32*saturate(1-abs(p.x+p.z)*.18);
     c=lerp(float3(.49,.62,.71),float3(.178,.265,.35),smoothstep(.5,5.7,r))*grad;
     c+=studio(dir,local,.82)*.052;
     c*=1-.33*smoothstep(4.65,5.4,r);
     if(_Court.x>.5){
      float keyLight=saturate(dot(n,normalize(float3(-.63,.76,.33))));
      float glint=pow(saturate(dot(n,normalize(v+float3(-.32,.8,.44)))),30);
      c=arenaDeck(i.p.xz,c)*(.36+.93*keyLight)+glint*float3(.075,.092,.102);
     }
    }else if(id==9||id==10||id==4){
     c=id==9?float3(.022,.85,1.5):id==10?float3(1.65,.24,.02):dye*1.75+.06;
    }else{
     float3 base=id==1?float3(.014,.024,.046):id==5?float3(.75,.84,.92):id==8?float3(.046,.096,.148):dye*.66;
     c=base*light+env*(.034+edge*.19)*_Polish+spec*.32;
    }
    if(_Court.x>.5&&id==9)c=courtColor();
    if(id==7||abs(i.p.y-13.8+sqrt(190.44-min(56.25,dot(i.p.xz,i.p.xz))))<.075)
     c*=contact(i.p.xz,_FluxContact)*contact(i.p.xz,_FluxRival);
    return half4(c,1);
   }
   ENDHLSL
  }
 }
}
