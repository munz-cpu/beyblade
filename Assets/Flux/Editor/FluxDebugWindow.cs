using UnityEditor;
using UnityEngine;

namespace Flux.Editor {
 public sealed class FluxDebugWindow : EditorWindow {
  [MenuItem("FLUX/디버그 도구",false,1)]
  public static void Open(){
   var w=GetWindow<FluxDebugWindow>("FLUX 디버그");
   w.minSize=new Vector2(340,390);
   w.Show();
  }
  [MenuItem("FLUX/게임 규칙 선택",false,20)]
  static void SelectRules(){
   var asset=Resources.Load<FluxRules>("League");
   if(asset){Selection.activeObject=asset;EditorGUIUtility.PingObject(asset);}
  }
  League game;
  int tier;
  bool passive,opposite=true;
  float playerSpeed=120,rivalSpeed=80;
  Vector2 scroll;
  static readonly string[] tiers={"현재 숙련도","전체 1단계","전체 2단계","전체 3단계"};
  int rankDraft,pointsDraft,category,gear,oldRank=-1,oldPoints=-1;
  static readonly string[] categories={"블레이드","래칫","드라이버"};
  string[] choices;
  int listed=-1;
  void ProgressEditor(){
   EditorGUILayout.Space(8);
   using(new EditorGUILayout.VerticalScope()){
    EditorGUILayout.LabelField("내 진행도   ·   로컬 저장",EditorStyles.boldLabel);
    if(oldRank!=game.DebugRank)oldRank=rankDraft=game.DebugRank;
    EditorGUILayout.LabelField($"현재 레벨 {game.DebugRank}    {game.DebugXP} XP");
    rankDraft=EditorGUILayout.IntSlider("계정 레벨",rankDraft,1,9);
    using(new EditorGUILayout.HorizontalScope()){
     using(new EditorGUI.DisabledScope(rankDraft==game.DebugRank)){
      if(GUILayout.Button("레벨 적용")){
       if(rankDraft>game.DebugRank||EditorUtility.DisplayDialog("레벨 낮추기","상위 기어가 다시 잠기며 착용 중인 잠긴 부품은 기본 부품으로 교체됩니다. 숙련도는 유지됩니다.","적용","취소"))
        game.DebugSetRank(rankDraft);
      }
     }
     using(new EditorGUI.DisabledScope(game.DebugRank==9))
      if(GUILayout.Button("모든 기어 해금  (Lv.9)"))game.DebugSetRank(9);
    }
    EditorGUILayout.Space(8);
    EditorGUILayout.LabelField("부품별 숙련도",EditorStyles.boldLabel);
    category=GUILayout.Toolbar(category,categories);
    if(choices==null||listed!=category){
     listed=category;gear=0;oldPoints=-1;
     choices=new string[game.DebugPartCount(category)];
     for(int i=0;i<choices.Length;i++)choices[i]=game.DebugPartName(category,i);
    }
    int pick=EditorGUILayout.Popup("부품",gear,choices);
    if(pick!=gear){gear=pick;oldPoints=-1;}
    int saved=game.DebugPoints(category,gear);
    if(oldPoints!=saved)oldPoints=pointsDraft=saved;
    EditorGUILayout.LabelField($"현재 숙련 {game.DebugTier(category,gear)}단계   ·   {saved}점");
    int max=game.DebugMasteryMax,mid=game.DebugMasteryMid;
    pointsDraft=EditorGUILayout.IntSlider("숙련도 점수",pointsDraft,0,max);
    using(new EditorGUILayout.HorizontalScope()){
     if(GUILayout.Button("1단계"))pointsDraft=0;
     if(GUILayout.Button("2단계"))pointsDraft=mid;
     if(GUILayout.Button("3단계"))pointsDraft=max;
    }
    using(new EditorGUI.DisabledScope(pointsDraft==saved)){
     int target=pointsDraft>=max?3:pointsDraft>=mid?2:1;
     if(GUILayout.Button($"{choices[gear]}   {target}단계 ({pointsDraft}점) 적용"))
      game.DebugSetPoints(category,gear,pointsDraft);
    }
    EditorGUILayout.LabelField("적용한 진행도는 플레이 종료 후에도 유지됩니다. 전체 해금은 숙련도를 변경하지 않습니다.",EditorStyles.wordWrappedLabel);
   }
  }
  void OnInspectorUpdate(){Repaint();}
  void OnGUI(){
   EditorGUILayout.Space(8);
   EditorGUILayout.LabelField("FLUX   /   전투 테스트",EditorStyles.boldLabel);
   if(!EditorApplication.isPlaying){
    EditorGUILayout.LabelField("SampleScene을 열고 플레이 모드에서 사용하세요.",EditorStyles.wordWrappedLabel);
    using(new EditorGUI.DisabledScope(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode))
     if(GUILayout.Button("플레이 모드 시작",GUILayout.Height(28)))EditorApplication.isPlaying=true;
    if(GUILayout.Button("게임 규칙 선택"))SelectRules();
    return;
   }
   if(!game)game=Object.FindAnyObjectByType<League>();
   if(!game){EditorGUILayout.LabelField("경기 초기화 대기 중");return;}
   EditorGUILayout.LabelField(game.DebugSummary);
   if(!game.DebugLocal){
    EditorGUILayout.LabelField("온라인에서는 테스트 조작이 잠깁니다.",EditorStyles.wordWrappedLabel);
    return;
   }
   scroll=EditorGUILayout.BeginScrollView(scroll);
   using(new EditorGUILayout.HorizontalScope()){
    using(new EditorGUI.DisabledScope(game.DebugStage>Stage.Options))
     if(GUILayout.Button("메뉴 연출 다시 보기"))game.DebugMenuIntro();
    using(new EditorGUI.DisabledScope(game.DebugCanStart))
     if(GUILayout.Button("메인 메뉴로"))game.DebugHome();
   }
   if(game.DebugCanEdit)ProgressEditor();
   if(game.DebugCanStart){
    EditorGUILayout.Space(10);
    EditorGUILayout.LabelField("장착한 팽이로 AI와 즉시 발사",EditorStyles.boldLabel);
    tier=EditorGUILayout.Popup("내 부품 3개",tier,tiers);
    passive=EditorGUILayout.Toggle("발사 후 조작 불가",passive);
    opposite=EditorGUILayout.Toggle("서로 반대 회전",opposite);
    if(GUILayout.Button("테스트 경기 시작",GUILayout.Height(32)))game.DebugBegin(passive,tier,opposite);
   }
   EditorGUILayout.LabelField(game.DebugNoRewards?"테스트 중 · 메뉴 복귀까지 보상 없음":"테스트 경기와 디버그로 개입한 경기에서는 XP와 숙련도를 지급하지 않습니다.",EditorStyles.wordWrappedLabel);
   if(game.DebugStage==Stage.Fight){
    Fighter(false,ref playerSpeed);
    Fighter(true,ref rivalSpeed);
   }else if(!game.DebugCanStart)EditorGUILayout.LabelField("전투 중 팽이별 수치와 조작 도구가 표시됩니다.");
   EditorGUILayout.EndScrollView();
  }
  void Fighter(bool rival,ref float speed){
   var r=game.DebugRotor(rival);
   if(!r)return;
   using(new EditorGUILayout.VerticalScope()){
    EditorGUILayout.LabelField((rival?"상대":"나")+"    "+r.blade.name+" / "+r.ratchet.name+" / "+r.bit.name,EditorStyles.boldLabel);
    EditorGUILayout.LabelField($"{(r.SpinSign>0?"시계":"반시계")}   {r.spin:F1} rad/s    이동 {r.V.magnitude:F1}    내구도 {r.Locks}/2");
    EditorGUI.ProgressBar(EditorGUILayout.GetControlRect(),Mathf.Clamp01(r.spin/200),"회전력");
    using(new EditorGUILayout.HorizontalScope()){
     speed=EditorGUILayout.Slider(speed,0,200);
     if(GUILayout.Button("회전 적용",GUILayout.Width(78)))game.DebugApply(rival,League.DebugAction.Spin,speed);
    }
    void Action(string title,League.DebugAction act){
     if(GUILayout.Button(title))game.DebugApply(rival,act);
    }
    using(new EditorGUILayout.HorizontalScope()){
     Action("스킬 충전",League.DebugAction.Charge);
     Action("내구도 −1",League.DebugAction.Lock);
     Action("버스트",League.DebugAction.Burst);
     Action("정지",League.DebugAction.Stop);
    }
    using(new EditorGUILayout.HorizontalScope()){
     Action("부분 패링 연출",League.DebugAction.Partial);
     Action("완벽 패링 연출",League.DebugAction.Perfect);
    }
   }
  }
 }
}
