using UnityEngine;
namespace Flux {
public partial class League {
 static readonly string[] courts={"클래식","핀볼","소용돌이","펄스"};
 static readonly string[] tactics={
  "기본 경기장입니다. 외곽 레일을 타고 강습하세요.",
  "타원형 경기장의 굴곡진 레인에서 범퍼를 맞혀 반사각을 노리세요.",
  "세 갈래 물결을 따라 흐름이 바뀝니다. 안팎의 회전 방향은 반대입니다.",
  "중앙 언덕에서 충격파가 퍼집니다. 원형 레일 안쪽의 청록 지대로 피하세요."
 };
 static readonly Color[] colors={new Color32(69,220,252,255),new Color32(255,173,63,255),new Color32(106,249,195,255),new Color32(255,111,154,255)};
 const string CourtKey="flux.court";
 int arena,choice,fieldEvent;
 bool picking;
 float fieldTime;
 Vector3 fieldPoint;
 int waveA,waveB;
 internal const float Post=2.62f,PostRadius=.78f,Safe=5.35f;
 void ResetField(){
  fieldTime=0;waveA=waveB=-1;fieldEvent=0;
  picking=false;
  Shader.SetGlobalVector("_Court",Vector4.zero);
  Shader.SetGlobalFloat("_VenuePreview",0);
 }
 void SelectCourt(bool open){
  picking=open;
  Shader.SetGlobalFloat("_VenuePreview",open?1:0);
  if(!open)Shader.SetGlobalVector("_Court",Vector4.zero);
  if(open)choice=arena;
  track.gameObject.SetActive(open);
  display.gameObject.SetActive(!open);
 }
 void CourtMenu(){
  Soft(32,20,417,681,26,panel);
  Text(62,50,391,"경기장 선택",35);

  for(int i=0;i<courts.Length;i++){
   float y=181+i*78;
   var hit=new Rect(65,y,352,68);
   bool selected=choice==i;
   if(selected||hit.Contains(Event.current.mousePosition))Soft(65,y,352,68,16,surface);
   Soft(71,y+24,11,20,6,colors[i]);
   Text(88,y+13,220,courts[i],24,selected?paper:muted);
   if(i==arena)Text(309,y+17,96,"사용 중",17,lemon,true);
   if(Tap(hit))choice=i;
  }
  if(Button(65,535,352,"이 경기장 선택",true,54)){
   arena=choice;PlayerPrefs.SetInt(CourtKey,arena);SelectCourt(false);
  }

  Hint(468,635,767,tactics[choice],18,paper,true);
 }
 void FieldView(int id,float seconds){
  float pulse=seconds/rules.wavePeriod;
  float swirl=seconds/rules.flowPeriod;
  Shader.SetGlobalVector("_Court",new Vector4(id,seconds,swirl,pulse-Mathf.Floor(pulse)));
  Shader.SetGlobalVector("_Zones",new Vector4(Post,PostRadius,Safe,rules.flowSplit));
 }
 void CourtPreview(){
  LoadVenue(choice);DrawVenue();FieldView(choice,Time.unscaledTime);
  var focus=new Vector3(-6.3f,-.1f,0);
  cam.transform.position=focus+new Vector3(0,26,-17);
  cam.transform.LookAt(focus);
 }
 void FieldStep(){
  if(arena==0)return;
  fieldTime+=Time.fixedDeltaTime;
  Affect(a,ref waveA);
  if(b)Affect(b,ref waveB);
 }
 void Affect(Rotor r,ref int lastWave){
  if(r.riding)return;
  var p=r.P;
  float radius=p.magnitude;
  if(arena==1){
   var center=new Vector3(Mathf.Sign(p.x)*Post,0,Mathf.Sign(p.z)*Post);
   Vector3 d=p-center;
   float limit=PostRadius+r.blade.radius;
   if(d.sqrMagnitude>limit*limit)return;
   Vector3 normal=d.sqrMagnitude<.0001f?-center.normalized:d.normalized;
   r.body.position=center+normal*(limit+.015f);
   if(Vector3.Dot(r.V,normal)>=0)return;
   r.body.linearVelocity=Vector3.Reflect(r.V,normal).normalized*Mathf.Clamp(r.V.magnitude*1.14f,rules.bumperKick,26);
   FieldHit(center+normal*PostRadius);
  }else if(arena==2&&radius<Track.Entry(p,rules.railEntry)){
   float flow=Mathf.Cos(Mathf.PI*fieldTime/rules.flowPeriod)*(radius<rules.flowSplit?1:-1);
   var tangent=Vector3.Cross(Vector3.up,p.normalized);
   r.body.AddForce(tangent*(rules.currentForce*flow*Mathf.Clamp01(radius)),ForceMode.Acceleration);
  }else if(arena==3){
   float cycle=fieldTime/rules.wavePeriod;
   int wave=Mathf.FloorToInt(cycle);
   float progress=(cycle-wave-.75f)*4;
   if(lastWave==wave||progress<0||radius>Safe||Mathf.Abs(radius-progress*Safe)>r.blade.radius)return;
   lastWave=wave;
   var outward=radius>.01f?p.normalized:(r==a?Vector3.back:Vector3.forward);
   r.body.linearVelocity=Vector3.ClampMagnitude(r.V+outward*rules.waveKick,23);
   FieldHit(p);
  }
 }
 void FieldHit(Vector3 p){
  fieldPoint=p;fieldEvent++;
  FieldFlash(p);
 }
 void FieldFlash(Vector3 p){
  Remember(p+Vector3.up*(Track.Height(p)+.4f),arena==1?Sfx.Deflect:Sfx.Dash,colors[arena],.31f);
  Flash(p+Vector3.up*(Track.Height(p)+.4f),colors[arena],19,6);
  Play(arena==1?Sfx.Deflect:Sfx.Dash,.34f);
 }
 void ArenaNotice(){
  if(arena==0)return;
  string name=courts[arena];
  if(stage==Stage.Fight&&arena==3){
   float t=Mathf.Repeat(fieldTime/rules.wavePeriod,1);
   Icon(Glyph.Pulse,53,39,36);
   Hint(80,21,190,t>=.75f?"충격파":"충격파 "+((.75f-t)*rules.wavePeriod).ToString("0.0")+"초",19,paper);
   return;
  }
  if(stage==Stage.Fight&&arena==2){
   Icon(Mathf.Cos(Mathf.PI*fieldTime/rules.flowPeriod)>0?Glyph.Clockwise:Glyph.Counter,53,39,34);
   Hint(80,21,194,Mathf.Cos(Mathf.PI*fieldTime/rules.flowPeriod)>0?"안쪽 시계 방향":"안쪽 반시계 방향",18,paper);
   return;
  }
  Hint(41,22,175,name,17,colors[arena]);
 }
}
}
