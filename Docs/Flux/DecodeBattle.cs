using UnityEngine;
using UnityEditor;
var c=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Flux/SoundSources/Battle794834.mp3");
var d=new float[c.samples*c.channels];if(c.frequency!=48000||!c.GetData(d,0))return "failed";
using(var w=new System.IO.BinaryWriter(System.IO.File.Create(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"battle.raw"))))for(int i=0;i<d.Length;i+=c.channels)w.Write(d[i]);
return c.length;
