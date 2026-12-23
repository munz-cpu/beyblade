using UnityEngine;
namespace Flux {
public partial class League {


 static readonly Color strikeColor=new(1,.28f,.12f);
 struct Cue { public int seen;public float pulse;public string move;public float previous,lastCd;public int blocks;public bool cracked,below;public float crackedAt; }
 Cue first,second;
 float bannerAt;

 bool rivalBanner,parried;
 ParryGrade bannerGrade;
 void SignatureFX(Rotor r,ref Cue cue){
  var p=r.model.position+Vector3.up*.55f;
  GearPulse(r,ref cue,p);
  var color=strikeColor;
  if(!cue.cracked&&r.Locks==1){
   cue.cracked=true;cue.crackedAt=Time.unscaledTime;
   var other=free?Nearest(r):r==a?b:a;
   float gap=other?Vector3.Dot(other.model.position-r.model.position,cam.transform.up):0;
   cue.below=Mathf.Abs(gap)<.05f?r==a:gap>0;
   if(!Guest)slow=Mathf.Max(slow,.47f);
   Flash(p,r==a?lemon:coral,16,6);Flash(p,Color.white,8,4);
   Remember(p,Sfx.Crack,r==a?lemon:coral,.88f,r==a);
   Play(Sfx.Crack,.81f);
  }
  if(cue.cracked&&r.Locks==1){
   float t=Time.unscaledTime-cue.crackedAt;
   Ring(p,Color.white,t,.25f,1.16f);
  }
  bool counter=r.counters!=cue.blocks;
  if(r.cd>cue.lastCd+.2f&&!r.Boosted){Remember(p,Sfx.Dash,r==a?cyan:gold,.23f);Play(Sfx.Dash,.41f);}
  cue.lastCd=r.cd;
  if(r.art>cue.previous||counter){
   bannerAt=Time.unscaledTime;rivalBanner=free?r!=Mine:(r==a)==Guest;parried=counter;bannerGrade=r.lastParry;
   if(!counter){Remember(p,Sfx.Special,color,.52f);Flash(p,color,54,12);Play(Sfx.Special,.64f);}
   else if(bannerGrade==ParryGrade.None){Flash(p,Color.white,54,12);Play(Sfx.Deflect,.57f);}
  }

  float age=Rotor.BankStart-r.art;
  if(cue.previous>Rotor.BankStart&&r.Casting&&!r.WindingUp)
   Flash(p,gold,18,8);
  if(r.Striking&&(cue.previous>Rotor.StrikeDuration||cue.previous<=0)){
   Remember(p,Sfx.Rail,color,.86f);Flash(p,color,44,18);Play(Sfx.Rail,.56f);
  }
  cue.previous=r.art;cue.blocks=r.counters;
  if(!r.Casting)return;
  if(r.Blocking)color=cyan;
  float radius=r.Blocking?1.15f:r.Striking?.84f:2.25f;
  for(int j=0;j<3;j++){
   float f=Mathf.Repeat((r.Casting?age:Time.time)*1.8f+j/3f,1);
   float size=r.Blocking?radius:!r.Striking?radius*(1-f):radius*(1+f);
   if(r.WindingUp){
    float remaining=Mathf.Clamp01(-age/rules.strikeWindup);
    size=.68f+remaining*2.15f+j*.15f;
    color=Color.Lerp(Color.white,strikeColor,remaining);
   }
   var center=p+Vector3.up*(r.Blocking?j*.34f:f*.5f);
   var q=Quaternion.Euler(r.Blocking?j*55:12,Time.time*245+j*60,0);
   Color c=j==1?Color.white:color;c.a=.8f-.48f*f;
   pulseTint.SetColor("_Tint",c);
   Graphics.DrawMesh(shockwave,Matrix4x4.TRS(center,q,Vector3.one*size),sparkFinish,0,cam,0,pulseTint,UnityEngine.Rendering.ShadowCastingMode.Off,false);
   for(int k=0;k<3;k++){
    var radial=q*Quaternion.Euler(0,k*120,0)*Vector3.forward;
    sparks.Emit(new ParticleSystem.EmitParams{position=center+radial*size,
     velocity=Vector3.Cross(Vector3.up,radial)*6+Vector3.up*3-radial,
     startSize=.105f,startLifetime=.19f,startColor=c},1);
   }
  }
 }
 void ArtHud(Rotor me){
  string state=me.Ready?"SPACE":me.WindingUp?"준비":me.Casting?(me.Striking?"돌진":"반동"):Mathf.FloorToInt(me.charge*100)+"%";
  Hint(45,614,143,"홍련 관통",19,paper);
  Hint(195,614,109,state,19,me.Ready?lemon:paper,true);
  Soft(45,659,259,6,3,rule);
  float fill=me.WindingUp?Mathf.Clamp01(1-(me.art-Rotor.BankStart)/rules.strikeWindup):me.charge;
  Soft(45,659,259*fill,6,3,me.WindingUp?strikeColor:me.Ready?lemon:muted);
  var foe=free?Nearest(me):Guest?a:b;
  if(foe&&foe.Ready){
   Icon(Glyph.Alert,568,77,31);
   Hint(590,59,146,"상대 스킬",17,coral);
  }
  float t=Time.unscaledTime-bannerAt;
  if(t<0||t>.83f)return;
  if(parried&&bannerGrade==ParryGrade.Partial){
   if(t<.5f){Hint(516,108,248,(rivalBanner?"상대":"나")+"    부분 패링",19,gold,true);}
   return;
  }
  float fade=Mathf.Clamp01((.83f-t)*5);
  Color accent=parried?(bannerGrade==ParryGrade.Partial?gold:cyan):strikeColor;accent.a=fade;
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
  Hint(x-206,135,118,rivalBanner?"상대":"나",19,accent,true);
  Hint(x-87,121,293,parried?(bannerGrade==ParryGrade.Perfect?"완벽 패링":bannerGrade==ParryGrade.Partial?"부분 패링":"패링"):"홍련 관통",36,new Color(1,1,1,fade),true);
  GUI.matrix=saved;
 }
}
}
