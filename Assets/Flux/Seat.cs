using UnityEngine;
namespace Flux {
 [System.Serializable] public struct Seat {
  public bool joined,ready,launched;
  public int points,outcome;
  public Kit kit;
  public Frame state;
 }
}
