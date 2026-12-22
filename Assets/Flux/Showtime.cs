using UnityEngine;
namespace Flux {
public partial class League {
 static readonly string[] arts={"홍련 관통","빙결 반사","폭풍의 눈","섬광 추격"};
 static readonly string[] tipsArt={"예열 후 일직선 돌파","충격 흡수 후 반격","주변 상대를 끌어당김","측면 돌파 후 재조준"};
 static readonly Color[] inks={new(1,.28f,.12f),new(.22f,.78f,1),new(.35f,1,.45f),new(.88f,.4f,1)};
 struct Cue { public float previous,lastCd;public int blocks; }
 Cue first,second;
 float bannerAt;
 int bannerStyle;
 bool rivalBanner,parried;
 ParryGrade bannerGrade;
 void SignatureFX(Rotor r,ref Cue cue){
  var p=r.model.position+Vector3.up*.55f;
  var color=inks[r.style];
  bool counter=r.counters!=cue.blocks;
  if(r.cd>cue.lastCd+.2f&&!r.Boosted)Play(Sfx.Dash,.41f);
  cue.lastCd=r.cd;
  if(r.art>cue.previous||counter){
   bannerAt=Time.unscaledTime;bannerStyle=r.style;rivalBanner=(r==a)==Guest;parried=counter;bannerGrade=r.lastParry;
   if(!counter){Flash(p,color,54,12);Play(Sfx.Special,.64f);}
   else if(bannerGrade==ParryGrade.None){Flash(p,Color.white,54,12);Play(Sfx.Deflect,.57f);}
  }

  float age=1.2f-r.art;
  if(r.Striking&&((r.style==0&&cue.previous>.74f)||(r.style==3&&cue.previous>=.48f&&r.art<.48f))){
   Flash(p,color,44,18);Play(Sfx.Rail,.56f);
  }
  cue.previous=r.art;cue.blocks=r.counters;
  if(!r.Casting)return;
  if(r.Blocking)color=cyan;
  float radius=r.Blocking?1.15f:r.style==2?rules.vortexRadius*.74f:r.Striking?.84f:2.25f;
  for(int j=0;j<3;j++){
   float f=Mathf.Repeat((r.Casting?age:Time.time)*1.8f+j/3f,1);
   float size=r.Blocking?radius:r.style==2||!r.Striking?radius*(1-f):radius*(1+f);
   var center=p+Vector3.up*(r.Blocking?j*.34f:f*.5f);
   var q=Quaternion.Euler(r.Blocking?j*55:12,Time.time*245+j*60,0);
   Color c=j==1?Color.white:color;c.a=.8f-.48f*f;
   pulseTint.SetColor("_Tint",c);
   Graphics.DrawMesh(shockwave,Matrix4x4.TRS(center,q,Vector3.one*size),sparkFinish,0,cam,0,pulseTint,UnityEngine.Rendering.ShadowCastingMode.Off,false);
   for(int k=0;k<3;k++){
    var radial=q*Quaternion.Euler(0,k*120,0)*Vector3.forward;
    sparks.Emit(new ParticleSystem.EmitParams{position=center+radial*size,
     velocity=Vector3.Cross(Vector3.up,radial)*6+Vector3.up*3-radial*(r.style==2?8:1),
     startSize=.105f,startLifetime=.19f,startColor=c},1);
   }
  }
 }
 void ArtHud(Rotor me){
  Box(28,606,295,74,panel);
  Text(44,615,274,arts[me.style]+"     "+(me.Ready?"스페이스":me.Casting?"발동 중":Mathf.FloorToInt(me.charge*100)+"%"),19,me.Ready?lemon:paper);
  Box(45,659,259,6,rule);
  Box(45,659,259*me.charge,6,me.Ready?lemon:muted);
  var foe=Guest?a:b;
  if(foe&&foe.Ready){Box(498,62,284,32,panel);Text(498,62,284,"상대 준비 완료    "+arts[foe.style],16,coral,true);}
  float t=Time.unscaledTime-bannerAt;
  if(t<0||t>.83f)return;
  if(parried&&bannerGrade==ParryGrade.Partial){
   if(t<.5f){Box(516,106,248,39,panel);Text(516,108,248,(rivalBanner?"상대":"나")+"    부분 패링",19,gold,true);}
   return;
  }
  float fade=Mathf.Clamp01((.83f-t)*5);
  Color accent=parried?(bannerGrade==ParryGrade.Partial?gold:cyan):inks[bannerStyle];accent.a=fade;
  var saved=GUI.matrix;
  if(Event.current.type==EventType.Repaint){
   for(int i=0;i<44;i++){
    float angle=i*360f/44;
    float rad=angle*Mathf.Deg2Rad;
    float edge=1/Mathf.Max(Mathf.Abs(Mathf.Cos(rad))/640,Mathf.Abs(Mathf.Sin(rad))/360);
    GUI.matrix=saved*Matrix4x4.TRS(new Vector3(640,360),Quaternion.Euler(0,0,angle),Vector3.one);
    float f=Mathf.Repeat(t*2+i*.618f,1);
    var c=accent;c.a*=.46f*(1-f);
    Box(edge*(.68f+f*.32f),0,edge*.34f,1+i%4,c);
   }
  }
  GUI.matrix=saved*Matrix4x4.Translate(new Vector3(0,-54,0));
  float x=640-290*Mathf.Pow(Mathf.Clamp01(1-t*8),3);
  GUI.matrix=GUI.matrix*Matrix4x4.Translate(new Vector3(x,156))*Matrix4x4.Rotate(Quaternion.Euler(0,0,-4))*Matrix4x4.Translate(new Vector3(-x,-156));
  Box(x-218,117,436,74,new Color(coal.r,coal.g,coal.b,.95f*fade));
  Box(x-238,113,422,4,accent);Box(x-173,191,410,4,accent);
  Text(x-206,135,118,rivalBanner?"상대":"나",19,accent,true);
  Text(x-87,121,293,parried?(bannerGrade==ParryGrade.Perfect?"완벽 패링":bannerGrade==ParryGrade.Partial?"부분 패링":"빙결 반사"):arts[bannerStyle],36,new Color(1,1,1,fade),true);
  GUI.matrix=saved;
 }
}
}
