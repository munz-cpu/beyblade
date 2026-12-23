using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using Flux;
if(Application.isPlaying)return "Stop Play Mode before baking";
var game=Object.FindAnyObjectByType<League>();
var lib=(PartsLibrary)typeof(League).GetField("library",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(game);
var rules=Resources.Load<FluxRules>("League");
const int cell=128,sz=512;
var old=RenderTexture.active;
var rt=RenderTexture.GetTemporary(sz,sz,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);
var image=new Texture2D(sz,sz,TextureFormat.RGBA32,false);
var sheet=new Texture2D(cell*8,cell*4,TextureFormat.RGBA32,false);
sheet.SetPixels32(new Color32[sheet.width*sheet.height]);
var globals=new[]{"_WorldSpaceCameraPos","_MainLightPosition","_MainLightColor"};
var prior=System.Array.ConvertAll(globals,n=>Shader.GetGlobalVector(n));
var cmd=new CommandBuffer();
try{
 for(int index=0;index<28;index++){
  int slot=index<12?0:index<20?1:2;
  int id=index-(slot==0?0:slot==1?12:20);
  var mesh=slot==0?lib.blades[id]:slot==1?lib.ratchets[id]:lib.bits[id];
  float extent=mesh.bounds.extents.magnitude*1.08f;
  var dir=Quaternion.Euler(slot==0?65:slot==1?32:-24,slot==2?32:18,0);
  var view=Matrix4x4.Scale(new Vector3(1,1,-1))*Matrix4x4.TRS(dir*Vector3.back*6,dir,Vector3.one).inverse;
  var projection=Matrix4x4.Ortho(-extent,extent,-extent,extent,.01f,16);
  var mpb=new MaterialPropertyBlock();
  mpb.SetColor("_Dye",rules.blades[id].tint);
  mpb.SetColor("_Trim",new Color(1,.76f,.38f));
  mpb.SetFloat("_Polish",1);mpb.SetFloat("_Grain",.55f);
  cmd.Clear();cmd.SetRenderTarget(rt);cmd.ClearRenderTarget(true,true,Color.clear);
  cmd.SetViewProjectionMatrices(view,projection);
  cmd.SetGlobalVector(globals[0],dir*Vector3.back*6);
  cmd.SetGlobalVector(globals[1],new Vector4(-.4f,.75f,-.52f,0));
  cmd.SetGlobalVector(globals[2],new Vector4(1.04f,1.06f,1.12f,1));
  var model=Matrix4x4.Translate(-mesh.bounds.center);
  cmd.DrawMesh(mesh,model,lib.coatings[id%lib.coatings.Length],0,0,mpb);
  cmd.DrawMesh(mesh,model,lib.resins[id%lib.resins.Length],1,0,mpb);
  Graphics.ExecuteCommandBuffer(cmd);
  RenderTexture.active=rt;image.ReadPixels(new Rect(0,0,sz,sz),0,0);image.Apply();
  var pixels=image.GetPixels32();
  int x0=sz,y0=sz,x1=0,y1=0;
  for(int i=0;i<pixels.Length;i++)if(pixels[i].a>8){
   x0=Mathf.Min(x0,i%sz);x1=Mathf.Max(x1,i%sz);y0=Mathf.Min(y0,i/sz);y1=Mathf.Max(y1,i/sz);
  }
  if(x1<=x0)throw new System.Exception("empty "+index);
  float step=Mathf.Max(x1-x0+1,y1-y0+1)/(cell-8f);
  var tile=new Color32[cell*cell];
  for(int y=0;y<cell;y++)for(int x=0;x<cell;x++){
   Color sum=Color.clear;
   for(int v=0;v<3;v++)for(int u=0;u<3;u++){
    int px=Mathf.RoundToInt((x0+x1)*.5f+(x-63.5f+(u-1)/3f)*step);
    int py=Mathf.RoundToInt((y0+y1)*.5f+(y-63.5f+(v-1)/3f)*step);
    if(px>=0&&px<sz&&py>=0&&py<sz)sum+=(Color)pixels[px+py*sz];
   }
   if(sum.a>0)tile[x+y*cell]=new Color(sum.r/sum.a,sum.g/sum.a,sum.b/sum.a,sum.a/9);
  }
  sheet.SetPixels32(index%8*cell,(3-index/8)*cell,cell,cell,tile);
 }
 sheet.Apply();
 var path="Assets/Flux/Resources/GearThumbnails.png";
 System.IO.File.WriteAllBytes(path,sheet.EncodeToPNG());
 AssetDatabase.ImportAsset(path);
 var importer=(TextureImporter)AssetImporter.GetAtPath(path);
 importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;
 importer.textureCompression=TextureImporterCompression.Uncompressed;
 importer.mipmapEnabled=true;importer.SaveAndReimport();
 return "28 baked";
}finally{
 for(int i=0;i<globals.Length;i++)Shader.SetGlobalVector(globals[i],prior[i]);
 cmd.Release();RenderTexture.active=old;RenderTexture.ReleaseTemporary(rt);
 Object.DestroyImmediate(image);Object.DestroyImmediate(sheet);
}
