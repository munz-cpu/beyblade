using UnityEngine;
using UnityEditor;
using System.Linq;
string log="";
foreach(var name in new[]{"click_001","impactPunch_heavy_001","forceField_002","thrusterFire_000","engineCircular_000","explosionCrunch_000","tick_001"}){
 var clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Flux/SoundSources/"+name+".ogg");
 clip.LoadAudioData();
 var data=new float[clip.samples*clip.channels];if(!clip.GetData(data,0))throw new System.Exception(name);
 var mono=new float[(int)(48000*clip.length)];
 for(int i=0;i<mono.Length;i++)mono[i]=data[Mathf.Min(clip.samples-1,(int)(i*(double)clip.frequency/48000))*clip.channels];
 var bytes=new byte[mono.Length*4];System.Buffer.BlockCopy(mono,0,bytes,0,bytes.Length);
 System.IO.File.WriteAllBytes(System.IO.Path.Combine(System.IO.Path.GetTempPath(),name+".raw"),bytes);
 log+=name+" "+clip.length+" peak "+mono.Max()+" ";
}
return log;
