using UnityEngine;
using System;
using Unity.Collections;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Networking.Transport.Utilities;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

using System.Text;
using System.IO;
using System.IO.Compression;
using System.Threading.Tasks;
namespace Flux {
public enum Stage { Menu, Garage, Options, Room, Aim, Count, Fight, Result, Final }
[Serializable] public struct Frame {
 public float charge,art,guard; public int counters,procs;
 public ParryGrade grade; public Vector3 velocity;
 public Vector3 p; public float spin,lean,stress,cd; public bool burst,riding,boost,reverseSpin;
 public Frame(Rotor a){procs=a.procs;reverseSpin=a.SpinSign<0;grade=a.lastParry;velocity=a.body.isKinematic?a.finishVelocity:a.V;charge=a.charge;art=a.art;guard=a.guard;counters=a.counters;p=a.P;spin=a.spin;lean=a.lean;stress=a.stress;cd=a.cd;burst=a.burst;riding=a.riding;boost=a.Boosted;}
 public void Apply(Rotor a,bool snap){
  a.procs=procs&511;a.lastParry=grade;a.remoteVelocity=velocity;
  a.charge=charge;a.art=art;a.guard=guard;a.counters=counters;
  a.transform.position=snap?p:Vector3.Lerp(a.transform.position,p,1-Mathf.Exp(-24*Time.unscaledDeltaTime));
  spin=Mathf.Clamp(spin,0,210);
  a.SpinSign=reverseSpin?-1:1;
  a.transform.Rotate(0,a.SpinSign*spin*Mathf.Rad2Deg*Time.deltaTime,0);
  a.spin=spin;a.lean=lean;a.phase+=a.SpinSign*Time.deltaTime*6;a.stress=stress;a.cd=cd;a.burst=burst;a.riding=riding;a.SetRemoteBoost(boost);
 }
}
[Serializable] public class Packet {
 public int slot;
 public Seat[] roster;
 public bool free,launchOnly;
 public int epoch,left,right,round,eventId,winner;
 public int arena,fieldEvent;
 public float fieldTime;
 public Vector3 fieldPoint;
 public bool railHit;
 public ParryGrade parryHit;
 public Stage stage;
 public Command input;
 public Frame a,b;
 public float clock,force,scale;
 public string result,stroke;
 public float duration;
 public Vector2 drag;
 public Vector3 point;
}
public sealed class Link:IDisposable {
 NetworkDriver driver;
 NetworkPipeline pipeline;
 public const int Seats=6;
 public bool Joinable=true;
 public Action<int> Left;
 readonly NetworkConnection[] peers=new NetworkConnection[Seats];
 readonly bool[] connected=new bool[Seats],activePeer=new bool[Seats];
 readonly float[] seen=new float[Seats];
 Task opening;
 bool disposed;
 static int onlineCount;
 static bool previousBackground;
 bool active,webSocket;
#if UNITY_EDITOR
 bool ipc;
#endif
 float last,next;
 string pending;
 public bool host {get;private set;}
 public string code {get;private set;}
 public bool Live {get;private set;}
 static Task login;
 static async Task Login(){
  if(UnityServices.State!=ServicesInitializationState.Initialized)await UnityServices.InitializeAsync();
  if(!AuthenticationService.Instance.IsSignedIn)await AuthenticationService.Instance.SignInAnonymouslyAsync();
 }
 public void Open(string input,bool create){
  host=create;
  pending=(input??"").Trim().ToUpperInvariant();
  if(!host&&string.IsNullOrEmpty(pending))throw new FormatException("참가 코드를 입력하세요.");
  last=Time.realtimeSinceStartup;
  if(onlineCount++==0){
   previousBackground=Application.runInBackground;
   Application.runInBackground=true;
  }
  active=true;
  opening=StartRelay();
 }
 async Task StartRelay(){
  if(login==null||login.IsCompleted)login=Login();
  await login;
  if(disposed||!Application.isPlaying)return;
  RelayServerData data;
  var service=RelayService.Instance;
  if(host){
   var allocation=await service.CreateAllocationAsync(Seats-1);
   if(disposed)return;
   pending=await service.GetJoinCodeAsync(allocation.AllocationId);
   data=allocation.ToRelayServerData(webSocket?"wss":"dtls");
  }else{
   var allocation=await service.JoinAllocationAsync(pending);
   data=allocation.ToRelayServerData(webSocket?"wss":"dtls");
  }
  if(disposed||!Application.isPlaying)return;
  var settings=new NetworkSettings(Allocator.Temp);
  try{
   settings.WithRelayParameters(ref data);
   settings.WithFragmentationStageParameters(payloadCapacity:16384);
   driver=webSocket?NetworkDriver.Create(new WebSocketNetworkInterface(),settings):NetworkDriver.Create(settings);
  }finally{settings.Dispose();}
  pipeline=driver.CreatePipeline(typeof(FragmentationPipelineStage),typeof(ReliableSequencedPipelineStage));
  if(driver.Bind(NetworkEndpoint.AnyIpv4)!=0)throw new Exception("Relay bind");
  if(host){
   if(driver.Listen()!=0)throw new Exception("Relay listen");
  }else{peers[0]=driver.Connect();seen[0]=Time.realtimeSinceStartup;}
  last=Time.realtimeSinceStartup;
 }
#if UNITY_EDITOR
 // Exercise the real pipeline and slot routing without an external service.
 public void OpenTest(bool create,ushort port){
  ipc=true;host=create;code=pending="IPC";last=Time.realtimeSinceStartup;
  var settings=new NetworkSettings(Allocator.Temp);
  settings.WithFragmentationStageParameters(payloadCapacity:16384);
  driver=NetworkDriver.Create(new IPCNetworkInterface(),settings);
  settings.Dispose();
  pipeline=driver.CreatePipeline(typeof(FragmentationPipelineStage),typeof(ReliableSequencedPipelineStage));
  var address=NetworkEndpoint.LoopbackIpv4.WithPort(port);
  if(create){
   if(driver.Bind(address)!=0||driver.Listen()!=0)throw new Exception("Test bind");
  }else{peers[0]=driver.Connect(address);seen[0]=last;}
 }
#endif
 // One compressed world snapshot shared by all guests. The connection owns its slot.
 static byte[] Encode(Packet p,bool server){
  var raw=Encoding.UTF8.GetBytes(JsonUtility.ToJson(p));
  if(!server)return raw;
  using var output=new MemoryStream();
  using(var zip=new DeflateStream(output,System.IO.Compression.CompressionLevel.Fastest,true))zip.Write(raw,0,raw.Length);
  return output.ToArray();
 }
 readonly byte[] decoded=new byte[16384];
 Packet Decode(byte[] payload){
  if(host)return JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(payload));
  using var input=new MemoryStream(payload);
  using var zip=new DeflateStream(input,CompressionMode.Decompress);
  int size=0;
  while(size<decoded.Length){
   int n=zip.Read(decoded,size,decoded.Length-size);
   if(n==0)return JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(decoded,0,size));
   size+=n;
  }
  throw new FormatException("Relay 패킷 크기 초과");
 }
 public void Tick(Action<Packet> read,Func<Packet> make){
  if(!Application.isPlaying||disposed)return;
  float now=Time.realtimeSinceStartup;
  if(opening!=null){
   if(now-last>40)throw new TimeoutException("Relay 연결 시간 초과");
   if(!opening.IsCompleted)return;
   if(!opening.IsCompletedSuccessfully){
    var error=opening.Exception?.GetBaseException();
    Debug.LogWarning("Relay: "+error?.GetType().Name+" "+(error as Unity.Services.Core.RequestFailedException)?.ErrorCode);
    throw new Exception(host?"Relay 방 생성 실패 · 서비스 연결 확인":"참가 실패 · 방 코드와 빈자리 확인");
   }
   opening=null;
  }
  driver.ScheduleUpdate().Complete();
#if UNITY_EDITOR
  var status=ipc?RelayConnectionStatus.Established:driver.GetRelayConnectionStatus();
#else
  var status=driver.GetRelayConnectionStatus();
#endif
  if(code==null&&!webSocket&&status!=RelayConnectionStatus.Established&&
     (status==RelayConnectionStatus.AllocationInvalid||now-last>8)){
   driver.Dispose();driver=default;peers[0]=default;connected[0]=false;
   webSocket=true;last=now;opening=StartRelay();return;
  }
  if(status==RelayConnectionStatus.AllocationInvalid)throw new Exception("Relay 연결이 종료되었습니다.");
  if(status==RelayConnectionStatus.Established)code=pending;
  if(host&&code!=null){
   NetworkConnection incoming;
   while((incoming=driver.Accept()).IsCreated){
    int id=1;
    while(id<Seats&&peers[id].IsCreated)id++;
    if(!Joinable||id==Seats){driver.Disconnect(incoming);continue;}
    peers[id]=incoming;connected[id]=true;seen[id]=now;
   }
  }
  if(code==null&&now-last>15)throw new TimeoutException("Relay 응답 시간 초과");
  bool send=now>=next;
  if(send)next=now+(host?.05f:.032f);
  byte[] bytes=null;
  Live=false;
  for(int id=host?1:0;id<(host?Seats:1);id++){
   var peer=peers[id];
   if(!peer.IsCreated)continue;
   bool drop=false;
   NetworkEvent.Type evt;
   while((evt=driver.PopEventForConnection(peer,out var reader))!=NetworkEvent.Type.Empty){
    if(evt==NetworkEvent.Type.Disconnect){drop=true;break;}
    if(evt==NetworkEvent.Type.Connect)connected[id]=true;
    if(evt!=NetworkEvent.Type.Data)continue;
    if(reader.Length>(host?4096:16384)){drop=true;break;}
    if(reader.Length<2){drop=true;break;}
    int assigned=host?id:reader.ReadByte();
    var payload=new byte[reader.Length-(host?0:1)];reader.ReadBytes(payload.AsSpan());
    try{
     var p=Decode(payload);
     if(p==null||!p.input.kit.Valid||!(Mathf.Abs(p.input.aim)<=360&&p.input.power>=0&&p.input.power<=1&&p.input.tilt>=0&&p.input.tilt<=32&&Mathf.Abs(p.input.x)<=1&&Mathf.Abs(p.input.z)<=1&&Mathf.Abs(p.input.dashX)<=1&&Mathf.Abs(p.input.dashZ)<=1))throw new FormatException();
     p.slot=assigned;
     read(p);seen[id]=now;activePeer[id]=true;
    }catch(Exception ex) when(host&&(ex is FormatException||ex is ArgumentException)){drop=true;break;}
   }
   if(drop||now-seen[id]>15){
    if(!host)throw new Exception("방과 연결이 끊겼거나 이미 경기가 시작되었습니다.");
    driver.Disconnect(peer);peers[id]=default;activePeer[id]=connected[id]=false;
    Left?.Invoke(id);continue;
   }
   Live|=activePeer[id];
   if(!connected[id]||!send)continue;
   if(driver.BeginSend(pipeline,peer,out var writer)!=0)continue;
   if(bytes==null){
    var snapshot=make();
    bytes=Encode(snapshot,host);
    if(snapshot.stage==Stage.Room||snapshot.stage>=Stage.Result)next=now+.15f;
   }
   if(host)writer.WriteByte((byte)id);
   if(bytes.Length+writer.Length>writer.Capacity){driver.AbortSend(writer);throw new FormatException("Relay 패킷 크기 초과");}
   writer.WriteBytes(bytes.AsSpan());
   driver.EndSend(writer);
  }
 }

 public void Dispose(){
  if(disposed)return;
  disposed=true;Live=false;
  if(active&&--onlineCount==0)Application.runInBackground=previousBackground;
  if(!driver.IsCreated)return;
  foreach(var peer in peers)if(peer.IsCreated)driver.Disconnect(peer);
  driver.ScheduleFlushSend().Complete();
  driver.Dispose();
 }
}
}
