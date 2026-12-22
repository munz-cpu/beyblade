using UnityEngine;
namespace Flux {
[System.Serializable]
public sealed class PartsLibrary {
 public Mesh[] blades, ratchets, bits;
 public Material[] coatings, resins;
 public Material motion;

 public void Fit(Transform assembly,Kit kit,FluxRules rules){
  int stock=kit.b%coatings.Length;
  var finish=new[]{coatings[stock],resins[stock]};
  SetPart(assembly.GetChild(0),blades[kit.b],.29f+rules.locks[kit.r].height,finish);
  SetPart(assembly.GetChild(1),ratchets[kit.r],.29f,finish);
  SetPart(assembly.GetChild(2),bits[kit.t],0,finish);
  var block=new MaterialPropertyBlock();
  for(int slot=0;slot<3;slot++)
   kit.Style(slot).Apply(assembly.GetChild(slot).GetComponent<MeshRenderer>(),rules.blades[kit.b].tint,block);
 }

 static void SetPart(Transform part,Mesh mesh,float height,Material[] finish){
  part.SetLocalPositionAndRotation(Vector3.up*height,Quaternion.identity);
  part.GetComponent<MeshFilter>().sharedMesh=mesh;
  part.GetComponent<MeshRenderer>().sharedMaterials=finish;
 }
}
}
