using UnityEngine;
namespace Flux {
public partial class League {
 MeshFilter floorMesh,railsMesh,glassMesh;
 MeshCollider shell;
 Mesh[] original;
 Mesh backdrop;
 Material stadium;
 MaterialPropertyBlock scenery;
 int loaded=-1;
 static Mesh AssetMesh(string key)=>Resources.Load<GameObject>("Arenas/"+key).GetComponentInChildren<MeshFilter>().sharedMesh;
 void InitVenue(){
  floorMesh=track.Find("Circuit").GetComponent<MeshFilter>();
  railsMesh=track.Find("Acceleration rails").GetComponent<MeshFilter>();
  glassMesh=track.Find("Safety shields").GetComponent<MeshFilter>();
  shell=track.GetComponentInChildren<MeshCollider>(true);
  original=new[]{floorMesh.sharedMesh,railsMesh.sharedMesh,glassMesh.sharedMesh,shell.sharedMesh};
  stadium=floorMesh.GetComponent<MeshRenderer>().sharedMaterial;
  scenery=new MaterialPropertyBlock();scenery.SetFloat("_Backdrop",1);
  LoadVenue(0);
 }
 void LoadVenue(int id){
  Track.Shape=id;
  if(id==loaded)return;
  floorMesh.sharedMesh=id==0?original[0]:AssetMesh("Deck"+id);
  railsMesh.sharedMesh=id==0?original[1]:null;
  glassMesh.sharedMesh=id==0?original[2]:AssetMesh("Glass"+id);
  shell.sharedMesh=id==0?original[3]:AssetMesh("Wall"+id);
  backdrop=AssetMesh("Backdrop"+id);loaded=id;
 }
 void DrawVenue(){
  Graphics.DrawMesh(backdrop,track.localToWorldMatrix,stadium,0,cam,0,scenery,UnityEngine.Rendering.ShadowCastingMode.Off,false);
 }
}
}
