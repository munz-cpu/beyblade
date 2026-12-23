using UnityEngine;
using UnityEngine.InputSystem;

namespace Flux {
// Physical key positions, independent of keyboard language and IME state.
public sealed class Ripcord {
 public const float Window=2f;
 public const int MinimumKeys=2,FullKeys=4;
 public int CountedKeys=>Mathf.Min(Path.Length,FullKeys);
 public const string Grid="1234567890QWERTYUIOPASDFGHJKL;ZXCVBNM,./";
 static readonly Key[] Keys={
  Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.Digit9,Key.Digit0,
  Key.Q,Key.W,Key.E,Key.R,Key.T,Key.Y,Key.U,Key.I,Key.O,Key.P,
  Key.A,Key.S,Key.D,Key.F,Key.G,Key.H,Key.J,Key.K,Key.L,Key.Semicolon,
  Key.Z,Key.X,Key.C,Key.V,Key.B,Key.N,Key.M,Key.Comma,Key.Period,Key.Slash
 };
 public string Path {get;private set;}="";
 public bool Complete {get;private set;}
 public float Seconds {get;private set;}
 public float Angle {get;private set;}
 public float Power {get;private set;}
 // Row offsets in standard key widths from the number row.
 public static float Offset(int row)=>row==0?0:row==1?.5f:row==2?.75f:1.25f;
 float lateral;
 bool straight;
 double start,lastPress;
 const double QuietTime=.15;
 int last;
 public static bool InZone(int index){
  int column=index%10;
  return column>=3&&column<=(index/10==2?6:5);
 }
 public static int Index(Key key)=>System.Array.IndexOf(Keys,key);
 public void Reset(){
  Drag=Vector2.zero;Path="";Complete=false;Seconds=Angle=Power=0;last=-1;lateral=0;straight=true;
 }
 public bool Press(Key key,double time){
  int i=Index(key);
  return i>=0&&Press(Grid[i],time);
 }
 public bool Press(char key,double time){
  int i=Grid.IndexOf(key);
  if(i<0)return false;
  if(Complete||Path.Length==0){
   // The bottom row releases the ripcord, so it cannot start a stroke.
   if(i>=30)return false;
   Reset();start=time;
  }else{
   if(i<10||Path.IndexOf(key)>=0||Path.Length>=16)return false;
   int step=i/10-last/10;
   // A swipe may brush another key on the same row or trail back onto a previous row.
   if(step<0)return false;
   // Missing intermediate rows are normal with rapid keyboard rollover.
   bool central=InZone(Grid.IndexOf(Path[0]));
   if(central&&!InZone(i))return false;
   if(!central&&Mathf.Abs(i%10-last%10)>Mathf.Max(1,step))return false;
  }
  if(last>=0){
   int row=i/10;
   straight &= i%10==last%10;
   // Blend the full path with the release point. Straight columns stay neutral.
   int origin=Grid.IndexOf(Path[0]);
   float drift=i%10+Offset(row)-(origin%10+Offset(origin/10));
   lateral+=drift;
   float bias=(lateral/Path.Length+drift)*.5f;
   Angle=straight||Mathf.Abs(bias)<.025f?0:-Mathf.Sign(bias)*Mathf.Clamp(Mathf.Round(Mathf.Abs(bias)*6)*8,8,56);
  }
  Path+=key;last=i;lastPress=time;
  return i>=30&&Finish();
 }
 public bool TryRelease(double now,bool deadline){
  if(!deadline&&now-lastPress<QuietTime)return false;
  return Finish();
 }
 bool Finish(){
  if(Complete||Path.Length<MinimumKeys)return false;
  Seconds=Mathf.Max(0,(float)(lastPress-start));
  const float fullPowerSeconds=.1f;
  float speed=fullPowerSeconds/Mathf.Max(fullPowerSeconds,Seconds);
  Power=speed*CountedKeys/FullKeys;
  Complete=true;return true;
 }
 public Vector2 Drag {get;private set;}
 public bool MouseShot=>Drag.y>0;
 public bool Reverse {get;private set;}
 public bool SetDrag(Vector2 drag,float seconds,bool reverse=false){
  if(!(drag.y>=.05f&&drag.y<=1.1f&&Mathf.Abs(drag.x)<=4&&seconds>=0&&seconds<=Window))return false;
  Reset();Reverse=reverse;Drag=drag;Seconds=seconds;
  Angle=Mathf.Clamp(Mathf.Atan2(-drag.x,drag.y)*Mathf.Rad2Deg,-56,56);
  float length=drag.magnitude;
  float distance=Mathf.Clamp01(length/.32f);
  float speed=Mathf.Clamp01(length/Mathf.Max(.01f,seconds)/2);
  Power=distance*(.28f+.72f*speed);
  Complete=true;
  return true;
 }
 public static bool Decode(Packet p,out Ripcord shot){
  if(p.drag==Vector2.zero)return Decode(p.stroke,p.duration,out shot);
  shot=new Ripcord();
  return string.IsNullOrEmpty(p.stroke)&&shot.SetDrag(p.drag,p.duration,p.input.reverseSpin);
 }
 public void Apply(ref Command cmd,bool guest){
  cmd.aim=guest?-Angle:Angle;
  cmd.mouseShot=MouseShot;cmd.reverseSpin=MouseShot&&Reverse;cmd.power=Power;cmd.tilt=3+Mathf.Abs(Angle)*.24f;
 }
 public static bool Decode(string path,float seconds,out Ripcord shot){
  shot=null;
  if(string.IsNullOrEmpty(path)||path.Length<MinimumKeys||path.Length>16||!(seconds>=0&&seconds<=Window))return false;
  var r=new Ripcord();
  for(int i=0;i<path.Length;i++)r.Press(path[i],seconds*i/(path.Length-1.0));
  if(r.Path!=path||(!r.Complete&&!r.Finish()))return false;
  shot=r;return true;
 }
}
}
