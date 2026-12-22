using UnityEngine;
using System;
using Unity.Collections;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

using System.Text;
using System.Threading.Tasks;
namespace Flux {
public enum Stage { Menu, Garage, Options, Room, Aim, Count, Fight, Result, Final }
[Serializable] public struct Frame {
 public float charge,art,guard; public int counters;
 public ParryGrade grade; public Vector3 velocity;
 public Vector3 p; public float spin,lean,stress,cd; public bool burst,riding,boost;
 public Frame(Rotor a){grade=a.lastParry;velocity=a.V;charge=a.charge;art=a.art;guard=a.guard;counters=a.counters;p=a.P;spin=a.spin;lean=a.lean;stress=a.stress;cd=a.cd;burst=a.burst;riding=a.riding;boost=a.Boosted;}
 public void Apply(Rotor a,bool snap){
  a.lastParry=grade;a.remoteVelocity=velocity;
  a.charge=charge;a.art=art;a.guard=guard;a.counters=counters;
  a.transform.position=snap?p:Vector3.Lerp(a.transform.position,p,1-Mathf.Exp(-24*Time.unscaledDeltaTime));
  spin=Mathf.Clamp(spin,0,210);
  a.transform.Rotate(0,spin*Mathf.Rad2Deg*Time.deltaTime,0);
  a.spin=spin;a.lean=lean;a.phase+=Time.deltaTime*6;a.stress=stress;a.cd=cd;a.burst=burst;a.riding=riding;a.SetRemoteBoost(boost);
 }
}
[Serializable] public class Packet {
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
 NetworkConnection peer;
 Task opening;
 bool disposed,connected;
 static int onlineCount;
 static bool previousBackground;
 bool active;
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
   var allocation=await service.CreateAllocationAsync(1);
   if(disposed)return;
   pending=await service.GetJoinCodeAsync(allocation.AllocationId);
   data=allocation.ToRelayServerData("dtls");
  }else{
   var allocation=await service.JoinAllocationAsync(pending);
   data=allocation.ToRelayServerData("dtls");
  }
  if(disposed||!Application.isPlaying)return;
  var settings=new NetworkSettings(Allocator.Temp);
  try{
   settings.WithRelayParameters(ref data);
   driver=NetworkDriver.Create(settings);
  }finally{settings.Dispose();}
  pipeline=driver.CreatePipeline(typeof(FragmentationPipelineStage),typeof(ReliableSequencedPipelineStage));
  if(driver.Bind(NetworkEndpoint.AnyIpv4)!=0)throw new Exception("Relay bind");
  if(host){
   if(driver.Listen()!=0)throw new Exception("Relay listen");
  }else peer=driver.Connect();
  last=Time.realtimeSinceStartup;
 }
 public void Tick(Action<Packet> read,Func<Packet> make){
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
  var status=driver.GetRelayConnectionStatus();
  if(status==RelayConnectionStatus.AllocationInvalid)throw new Exception("Relay 연결이 종료되었습니다.");
  if(status==RelayConnectionStatus.Established)code=pending;
  if(host&&!peer.IsCreated&&code!=null){
   peer=driver.Accept();
   if(!peer.IsCreated)return;
   connected=true;last=now;
  }
  if(now-last>15)throw new TimeoutException("Relay 응답 시간 초과");
  if(!peer.IsCreated)return;
  NetworkEvent.Type evt;
  while((evt=driver.PopEventForConnection(peer,out var reader))!=NetworkEvent.Type.Empty){
   if(evt==NetworkEvent.Type.Disconnect)throw new Exception("상대와 연결이 끊겼습니다.");
   if(evt==NetworkEvent.Type.Connect)connected=true;
   if(evt!=NetworkEvent.Type.Data)continue;
   if(reader.Length>16384)throw new FormatException();
   var payload=new byte[reader.Length];
   reader.ReadBytes(payload.AsSpan());
   var p=JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(payload));
 
   if(p==null||!p.input.kit.Valid||!(Mathf.Abs(p.input.aim)<=70&&p.input.power>=0&&p.input.power<=1&&p.input.tilt>=0&&p.input.tilt<=32&&Mathf.Abs(p.input.x)<=1&&Mathf.Abs(p.input.z)<=1&&Mathf.Abs(p.input.dashX)<=1&&Mathf.Abs(p.input.dashZ)<=1))throw new FormatException();
   read(p);last=now;Live=true;
  }
  if(!connected||now<next)return;
  if(driver.BeginSend(pipeline,peer,out var writer)!=0)return;
  var bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(make()));
  if(bytes.Length>writer.Capacity){driver.AbortSend(writer);throw new FormatException();}
  writer.WriteBytes(bytes.AsSpan());
  if(driver.EndSend(writer)<0)throw new Exception("Relay 전송 실패");
  next=now+.032f;
 }
 public void Dispose(){
  if(disposed)return;
  disposed=true;Live=false;
  if(active&&--onlineCount==0)Application.runInBackground=previousBackground;
  if(!driver.IsCreated)return;
  if(peer.IsCreated){driver.Disconnect(peer);driver.ScheduleFlushSend().Complete();}
  driver.Dispose();
 }
}
}
