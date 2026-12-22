using UnityEngine;
using System.Linq;
var league=Object.FindAnyObjectByType<Flux.League>();
if(!league)return "Enter Play Mode in SampleScene first";
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object Get(string key)=>typeof(Flux.League).GetField(key,flags).GetValue(league);
var library=(Flux.PartsLibrary)Get("library");
var rules=(Flux.FluxRules)Get("rules");
var model=(Transform)Get("display");
var previous=((Flux.Command)Get("user")).kit;
var original=model.GetComponentsInChildren<MeshFilter>(true);
int count=0;
try {
 for(int i=0;i<36;i++){
  library.Fit(model,new Flux.Kit{b=i/9,r=i/3%3,t=i%3},rules);
  if(original.Length==3&&original.All(m=>m.sharedMesh.vertexCount>0&&m.sharedMesh.subMeshCount==2&&m.GetComponent<MeshRenderer>().sharedMaterials.All(x=>x!=null)))count++;
 }
}finally{library.Fit(model,previous,rules);}
return $"combinations={count}/36";
