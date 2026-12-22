using UnityEngine;
namespace Flux {
[System.Serializable]
public struct PaintJob {
 public int dye,trim,pattern,finish;
 public static readonly Color[] Palette={
  Color.white,new Color(.97f,.11f,.17f),new Color(1,.42f,.05f),new Color(1,.8f,.12f),
  new Color(.66f,1,.08f),new Color(.025f,.84f,.4f),new Color(.04f,.94f,1),new Color(.13f,.35f,1),
  new Color(.55f,.18f,1),new Color(1,.19f,.65f),new Color(.9f,.95f,1),new Color(.095f,.105f,.17f)
 };
 public bool Valid=>dye>=0&&dye<Palette.Length&&trim>=0&&trim<Palette.Length&&
   pattern>=0&&pattern<5&&finish>=0&&finish<4;
 public void Apply(MeshRenderer renderer,Color stock,MaterialPropertyBlock block){
  block.Clear();
  block.SetColor("_Dye",dye==0?stock:Palette[dye]);
  block.SetColor("_Trim",trim==0?new Color(1,.76f,.38f):Palette[trim]);
  block.SetFloat("_Pattern",pattern);
  block.SetFloat("_Surface",finish);
  block.SetFloat("_Polish",finish==1?.28f:finish==2?1.45f:1);
  block.SetFloat("_Grain",finish==1?.95f:finish==2?.08f:.55f);
  renderer.SetPropertyBlock(block);
 }
}
}
