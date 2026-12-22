using UnityEngine;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
namespace Flux {
public enum Stage { Menu, Garage, Options, Room, Aim, Count, Fight, Result, Final }
[Serializable] public struct Frame {
 public Vector3 p; public float spin,lean,stress,cd; public bool burst;
 public Frame(Rotor a){p=a.P;spin=a.spin;lean=a.lean;stress=a.stress;cd=a.cd;burst=a.burst;}
 public void Apply(Rotor a,bool snap){
  a.transform.position=snap?p:Vector3.Lerp(a.transform.position,p,1-Mathf.Exp(-24*Time.unscaledDeltaTime));
  spin=Mathf.Clamp(spin,0,210);
  a.transform.Rotate(0,spin*Mathf.Rad2Deg*Time.deltaTime,0);
  a.spin=spin;a.lean=lean;a.phase+=Time.deltaTime*6;a.stress=stress;a.cd=cd;a.burst=burst;
 }
}
[Serializable] public class Packet {
 public int epoch,left,right,round,eventId;
 public Stage stage;
 public Command input;
 public Frame a,b;
 public float clock,force,scale;
 public string result;
 public Vector3 point;
}
public sealed class Link:IDisposable {
 TcpListener server;
 TcpClient peer;
 Task connecting,sending;
 byte[] buffer=new byte[16384];
 int used;
 float last=Time.realtimeSinceStartup,next;
 public bool host;
 public string code;
 public bool Live=>peer!=null&&connecting==null;
 public void Open(string address,int port,bool create){
  host=create;
  if(create){
   server=new TcpListener(IPAddress.Any,port);server.Start(1);
   if(string.IsNullOrWhiteSpace(address))address=Array.Find(Dns.GetHostAddresses(Dns.GetHostName()),x=>x.AddressFamily==AddressFamily.InterNetwork)?.ToString()??"127.0.0.1";
  }else{
   var pair=Encoding.ASCII.GetString(Convert.FromBase64String(address.Trim())).Split(':');
   address=pair[0];port=int.Parse(pair[1]);
  }
  var ip=IPAddress.Parse(address);
  if(ip.AddressFamily!=AddressFamily.InterNetwork)throw new FormatException("IPv4 only");
  code=Convert.ToBase64String(Encoding.ASCII.GetBytes(ip+":"+port));
  if(!create){peer=new TcpClient{NoDelay=true};connecting=peer.ConnectAsync(ip,port);}
 }
 public void Tick(Action<Packet> read,Func<Packet> make){
  float now=Time.realtimeSinceStartup;
  if(peer==null){
   if(!server.Pending())return;
   peer=server.AcceptTcpClient();peer.NoDelay=true;server.Stop();last=now;
  }
  if(now-last>10)throw new TimeoutException();
  if(connecting!=null){
   if(!connecting.IsCompleted)return;
   connecting.GetAwaiter().GetResult();connecting=null;
  }
  var stream=peer.GetStream();
  if(peer.Client.Poll(0,SelectMode.SelectRead)&&peer.Available==0)throw new Exception("Disconnected");
  if(stream.DataAvailable){
   int n=stream.Read(buffer,used,buffer.Length-used);
   if(n==0)throw new FormatException();
   used+=n;
   int start=0;
   for(int i=0;i<used;i++)if(buffer[i]==10){
    var p=JsonUtility.FromJson<Packet>(Encoding.UTF8.GetString(buffer,start,i-start));
    if(p==null||!p.input.kit.Valid||!(Mathf.Abs(p.input.aim)<=70&&p.input.power>=0&&p.input.power<=1&&p.input.tilt>=0&&p.input.tilt<=32&&Mathf.Abs(p.input.x)<=1&&Mathf.Abs(p.input.z)<=1))throw new FormatException();
    read(p);last=now;start=i+1;
   }
   used-=start;Array.Copy(buffer,start,buffer,0,used);
  }
  if(now<next||sending!=null&&!sending.IsCompleted)return;
  sending?.GetAwaiter().GetResult();
  var bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(make())+"\n");
  sending=stream.WriteAsync(bytes,0,bytes.Length);next=now+.032f;
 }
 public void Dispose(){server?.Stop();peer?.Close();}
}
}
