using UnityEngine;
using UnityEditor;
using System.Linq;
using System.IO;
var folder="Assets/Flux/Resources/Audio";
Directory.CreateDirectory(folder);
int hz=32000;
float[] mix=null;
void Layer(string id,float at,float gain,float pitch=1,float offset=0,float fade=.004f){
 var c=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Flux/SoundSources/"+id+".ogg");
 var data=new float[c.samples*c.channels];if(!c.GetData(data,0))throw new System.Exception(id);
 for(int i=(int)(hz*at);i<mix.Length;i++){
  float t=(float)i/hz-at;
  float index=(t*pitch+offset)*c.frequency;
  int j=(int)index;
  if(j<0||j+1>=c.samples)break;
  float y=0;for(int k=0;k<c.channels;k++)y+=Mathf.Lerp(data[j*c.channels+k],data[(j+1)*c.channels+k],index-j);
  mix[i]+=gain*y/c.channels*Mathf.Clamp01(t/fade)*Mathf.Clamp01((mix.Length-i)/(float)hz/.075f);
 }
}
void Cue(string id,float seconds,System.Action layers){
 mix=new float[(int)(hz*seconds)];layers();
 float peak=mix.Max(x=>Mathf.Abs(x));
 if(peak<.01f)throw new System.Exception(id);
 using(var w=new BinaryWriter(File.Create(folder+"/"+id+".wav"))){
  void Tag(string name)=>w.Write(System.Text.Encoding.ASCII.GetBytes(name));
  Tag("RIFF");w.Write(36+mix.Length*2);Tag("WAVEfmt ");w.Write(16);w.Write((short)1);w.Write((short)1);w.Write(hz);w.Write(hz*2);w.Write((short)2);w.Write((short)16);Tag("data");w.Write(mix.Length*2);
  foreach(float f in mix)w.Write((short)(26000*System.Math.Tanh(f*1.65/peak)));
 }
}
Cue("Menu",.12f,()=>Layer("click_001",0,1,1.12f,0,.0005f));
Cue("Fit",.24f,()=>{Layer("toggle_002",0,1);Layer("impactMetal_light_002",.05f,.42f,1.15f);});
Cue("Count",.13f,()=>Layer("select_002",0,1,.7f,0,.0003f));
Cue("Go",.23f,()=>Layer("open_001",0,1,1.06f));
Cue("Launch",.59f,()=>{
 for(int i=0;i<7;i++)Layer("tick_001",i*.028f-i*i*.0016f,.49f,.86f+i*.085f,0,.0004f);
 Layer("engineCircular_000",.02f,.47f,1.65f,.36f,.05f);Layer("thrusterFire_000",.085f,.24f,1.23f,.2f,.06f);Layer("impactMetal_medium_002",.12f,.6f);});
Cue("Dash",.27f,()=>{Layer("thrusterFire_000",0,.56f,1.32f,.25f,.034f);Layer("open_001",0,.47f,.8f);});
Cue("Rail",.45f,()=>{Layer("thrusterFire_000",0,.6f,.8f,.37f,.02f);Layer("impactMetal_002",.02f,.6f,1.45f);});
Cue("Special",.89f,()=>{Layer("forceField_002",0,.64f,1.12f);Layer("explosionCrunch_000",.33f,.65f);});
Cue("Perfect",.8f,()=>{Layer("impactPunch_heavy_001",0,.66f);Layer("impactBell_heavy_002",.014f,.86f,1.36f);Layer("forceField_002",.06f,.31f,1.45f);});
Cue("Deflect",.29f,()=>Layer("impactPlate_heavy_002",0,1,1.65f));
Cue("Burst",.85f,()=>{Layer("explosionCrunch_000",0,.72f);Layer("impactGlass_medium_000",.025f,.84f);Layer("impactMetal_medium_002",.28f,.63f);Layer("impactMetal_light_002",.47f,.43f);});
Cue("Win",.66f,()=>Layer("confirmation_002",0,1));
Cue("Lose",.32f,()=>Layer("error_001",0,1,.74f));
for(int i=0;i<2;i++){
 Cue("Light"+i,.27f,()=>Layer("impactMetal_light_00"+(i+1),0,1));
 Cue("Hit"+i,.35f,()=>{Layer("impactMetal_medium_00"+(i*2),0,1);Layer("impactPunch_heavy_001",0,.34f);});
 Cue("Heavy"+i,.51f,()=>{Layer("impactMetal_heavy_00"+(1+i*2),0,.84f);Layer("impactPunch_heavy_001",0,.79f,.83f);Layer("impactPlate_heavy_002",.025f,.33f);});
}
AssetDatabase.Refresh();
return Directory.GetFiles(folder,"*.wav").Length;
