using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MEJA.V03
{
    /// <summary>组装固定地貌、DSP 时钟、移动、频谱、节点判定和结算。</summary>
    public sealed class RhythmLevel : MonoBehaviour
    {
        private GrayboxConfig config;
        private GrayboxUi ui;
        private TerrainProfile terrain;
        private Rigidbody2D player;
        private Camera view;
        private WorldSwitchController switching;
        private RhythmClock clock;
        private AudioSource music;
        private SpectrumAnalyzer analyzer;
        private SpectrumCurve spectrum;
        private RhythmCueSchedule cueSchedule;
        private BeatResult[] results;
        private bool[] nodeShown;
        private int[] nodeFirstShownFrame;
        private readonly List<LineRenderer> markers = new List<LineRenderer>();
        private Sprite actorSprite;
        private Text status, feedback, debug, anchorHint;
        private LineRenderer surfaceAnchor, undergroundAnchor;
        private bool finished;
        private GrayboxArea lastCueArea = GrayboxArea.Surface;
        private int hit, miss;
        private float feedbackUntil;

        /// <summary>从配置创建样板；不改动任何实时频谱对应的碰撞体。</summary>
        public void Initialize(GrayboxConfig settings, GrayboxUi panel)
        {
            config=settings; ui=panel; view=Camera.main;
            if (!config.ValidateRhythm(out string error))
            {
                ui.Label("缺少跑图素材","跑图配置错误："+error,0,0,1100,80,26);
                ui.Button("返回模式","返回模式选择",0,-100,300,50,GameFlow.OpenMenu); enabled=false; return;
            }
            terrain=new TerrainProfile(transform,config);
            player=CreatePlayer(); switching=new WorldSwitchController(this,terrain,player,view,config);
            music=gameObject.AddComponent<AudioSource>(); music.spatialBlend=0f;
            clock=new RhythmClock(music,config.runMusic,config.offsetSeconds);
            analyzer=SpectrumAnalyzer.ForSpectrumCurve(music); spectrum=new SpectrumCurve(transform,config.lineMaterial);
            results=new BeatResult[config.nodes.Length];
            nodeShown=new bool[config.nodes.Length];
            nodeFirstShownFrame=new int[config.nodes.Length];
            cueSchedule=new RhythmCueSchedule(config);
            foreach (BeatNodeData node in config.nodes) markers.Add(CreateMarker(node));
            surfaceAnchor=CreateAnchor(GrayboxArea.Surface); undergroundAnchor=CreateAnchor(GrayboxArea.Underground);
            status=ui.Label("跑图状态","",0,320,1150,45,22);
            feedback=ui.Label("判定反馈","",0,245,600,55,30);
            anchorHint=ui.Label("切换提示","",0,-230,950,45,21);
            debug=ui.Label("调试信息","",0,-310,1200,38,17);
            ui.Button("返回模式","Esc 返回模式",-500,-250,240,48,GameFlow.OpenMenu);
            ui.Button("重新开始","R 重新开始",500,-250,240,48,GameFlow.RetryGraybox);
        }

        /// <summary>用相同的水平速度走固定地形，按 E 在锚点切换路径。</summary>
        private void Update()
        {
            if (clock==null) return;
            IGameInputSource input=GameInput.Current;
            if (input.PausePressed) { GameFlow.OpenMenu(); return; }
            if (input.RestartPressed) { GameFlow.RetryGraybox(); return; }
            if (finished) return;
            if (input.CollectPressed) switching.TrySwitch();
            analyzer.Update(Time.deltaTime);
            surfaceAnchor.enabled=switching.Area==GrayboxArea.Surface;
            undergroundAnchor.enabled=switching.Area==GrayboxArea.Underground;
            UpdateNodes();
            int beat=clock.Beat(config.bpm);
            status.text=$"第 {beat} 拍    命中 {hit}    错过 {miss}    {switching.Area switch { GrayboxArea.Surface => "地面", _ => "地下" }}";
            if (switching.Area==GrayboxArea.Underground && cueSchedule.UnscheduledUndergroundCount>0)
                anchorHint.text="剩余音乐不足以安排全部地下节点，可按 R 重试";
            else if (switching.IsNearAnchor && !switching.IsSwitching) anchorHint.text="按 E 切换地面 / 地下";
            else if (switching.Area==GrayboxArea.Underground) anchorHint.text="地下沿原路线返回：按 D / → 前进，按拍点抵达圆环";
            else anchorHint.text="A / D 移动，按拍点抵达圆环；青色竖线处可切换";
            if (Time.time>feedbackUntil) feedback.text="";
            UpdateDebug(input.MoveAxis);
            double duration=Mathf.Min(config.durationSeconds,config.runMusic.length);
            if (clock.AudioTime>=duration) Complete();
        }

        /// <summary>按当前路径的屏幕方向移动角色，限制其不越出地形。</summary>
        private void FixedUpdate()
        {
            if (player==null || finished || switching.IsSwitching) return;
            int axis=Mathf.Clamp(GameInput.Current.MoveAxis,-1,1);
            // 地下视图旋转后反向映射水平输入，使按键方向与屏幕方向一致。
            if (switching.Area==GrayboxArea.Underground) axis=-axis;
            Vector2 velocity=player.linearVelocity; velocity.x=axis*config.moveSpeed; player.linearVelocity=velocity;
            Vector2[] points=terrain.Points(switching.Area);
            float min=points[0].x, max=points[points.Length-1].x;
            if (player.position.x<min || player.position.x>max) player.position=new Vector2(Mathf.Clamp(player.position.x,min,max),player.position.y);
        }

        /// <summary>让摄像机跟随角色，切换动画期间交由切换控制器处理。</summary>
        private void LateUpdate()
        {
            if (player==null) return;
            // 切换动画开始时碰撞路径已切换，频谱曲线同步贴合目标路径的中轴。
            GrayboxArea visibleArea = switching.IsSwitching
                ? (switching.Area==GrayboxArea.Surface ? GrayboxArea.Underground : GrayboxArea.Surface)
                : switching.Area;
            Vector2[] points=terrain.Points(visibleArea);
            if (!switching.IsSwitching)
            {
                float min=points[0].x, max=points[points.Length-1].x;
                float halfWidth=view.orthographicSize*1280f/720f;
                float x=max-min>2*halfWidth ? Mathf.Clamp(player.position.x,min+halfWidth,max-halfWidth) : (min+max)*.5f;
                view.transform.position=new Vector3(x,terrain.Height(switching.Area,player.position.x)+config.rhythmCameraHeight,-10f);
            }
            if (!finished)
            {
                // 为曲线和线宽保留边距，避免设置较大振幅时顶到屏幕边缘。
                float safeHeight=Mathf.Max(0f,view.orthographicSize-Mathf.Abs(config.rhythmCameraHeight)-.5f);
                spectrum.Draw(points,analyzer.Bands,config.spectrumGain,Mathf.Min(config.spectrumHeight,safeHeight));
            }
        }

        /// <summary>创建带固定碰撞体的占位角色，并放在地面起点。</summary>
        private Rigidbody2D CreatePlayer()
        {
            GameObject obj=new GameObject("跑图角色",typeof(Rigidbody2D),typeof(BoxCollider2D),typeof(SpriteRenderer)); obj.transform.SetParent(transform,false);
            Rigidbody2D body=obj.GetComponent<Rigidbody2D>(); body.gravityScale=2f; body.freezeRotation=true; body.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
            BoxCollider2D collider=obj.GetComponent<BoxCollider2D>(); collider.size=new Vector2(.5f,.7f); collider.offset=new Vector2(0,.35f);
            SpriteRenderer renderer=obj.GetComponent<SpriteRenderer>(); actorSprite=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,1,1),new Vector2(.5f,0),1f);
            renderer.sprite=actorSprite; renderer.sharedMaterial=config.lineMaterial; renderer.color=new Color(.9f,.9f,.55f); renderer.sortingOrder=5;
            GameObject visual=new GameObject("角色色块",typeof(SpriteRenderer)); visual.transform.SetParent(obj.transform,false);
            SpriteRenderer child=visual.GetComponent<SpriteRenderer>(); child.sprite=actorSprite; child.sharedMaterial=config.lineMaterial; child.color=renderer.color; child.sortingOrder=5;
            visual.transform.localScale=new Vector3(.5f,.7f,1); renderer.enabled=false;
            float x=terrain.SurfacePoints[0].x+1.2f;
            Vector2 spawn=new Vector2(x,terrain.Height(GrayboxArea.Surface,x)+.04f);
            obj.transform.position=spawn; body.position=spawn; Physics2D.SyncTransforms();
            return body;
        }

        private LineRenderer CreateMarker(BeatNodeData node)
        {
            GameObject obj=new GameObject("节拍节点",typeof(LineRenderer)); obj.transform.SetParent(transform,false);
            LineRenderer ring=obj.GetComponent<LineRenderer>(); ring.sharedMaterial=config.lineMaterial; ring.useWorldSpace=false;
            ring.loop=true; ring.positionCount=40; ring.widthMultiplier=.08f; ring.sortingOrder=6;
            ring.startColor=ring.endColor=new Color(1f,.91f,.5f); ring.enabled=false;
            for(int i=0;i<ring.positionCount;i++) { float angle=i*Mathf.PI*2f/ring.positionCount; ring.SetPosition(i,new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)); }
            return ring;
        }

        /// <summary>在两条路径的配对锚点画青色竖线，提示 E 键切换位置。</summary>
        private LineRenderer CreateAnchor(GrayboxArea area)
        {
            GameObject obj=new GameObject("切换锚点 "+area,typeof(LineRenderer)); obj.transform.SetParent(transform,false);
            LineRenderer line=obj.GetComponent<LineRenderer>(); line.sharedMaterial=config.lineMaterial; line.useWorldSpace=true;
            line.positionCount=2; line.widthMultiplier=.08f; line.sortingOrder=4;
            line.startColor=line.endColor=new Color(.25f,1f,.9f,.85f);
            float y=terrain.Height(area,config.switchX);
            line.SetPosition(0,new Vector3(config.switchX,y,0)); line.SetPosition(1,new Vector3(config.switchX,y+1.5f,0));
            return line;
        }

        /// <summary>地下按切换后重拍重新排程；节点显示后才可判定命中。</summary>
        private void UpdateNodes()
        {
            double now=clock.SongTime;
            if (!switching.IsSwitching && switching.Area != lastCueArea)
            {
                lastCueArea=switching.Area;
                if(switching.Area==GrayboxArea.Underground)
                {
                    cueSchedule.StartUnderground(now,results);
                    for(int i=0;i<results.Length;i++)
                        if(config.nodes[i].area==GrayboxArea.Underground && results[i]==BeatResult.Pending) nodeShown[i]=false;
                }
            }
            for(int i=0;i<config.nodes.Length;i++)
            {
                BeatNodeData node=config.nodes[i]; LineRenderer marker=markers[i];
                Vector2 target=node.position;
                marker.transform.position=target;
                bool underground=node.area==GrayboxArea.Underground;
                if(underground && (!cueSchedule.UndergroundStarted || switching.Area!=GrayboxArea.Underground || switching.IsSwitching))
                { marker.enabled=false; continue; }
                double showAt=cueSchedule.CueTimes[i], hitAt=cueSchedule.HitTimes[i];
                bool visible=results[i]==BeatResult.Pending && !switching.IsSwitching && node.area==switching.Area &&
                    now>=showAt && now<=hitAt+config.hitWindowSeconds;
                if(visible && !nodeShown[i]) { nodeShown[i]=true; nodeFirstShownFrame[i]=Time.frameCount; }
                // 至少跨过首次显示的帧，避免节点在尚未渲染给玩家时就被命中。
                bool shownInEarlierFrame=nodeShown[i] && Time.frameCount>nodeFirstShownFrame[i];
                if (results[i]==BeatResult.Pending && !switching.IsSwitching &&
                    (shownInEarlierFrame || now>hitAt+config.hitWindowSeconds))
                {
                    BeatResult result=BeatJudge.EvaluateAt(node,hitAt,now,config.hitWindowSeconds,player.position+Vector2.up*.35f,target,switching.Area);
                    if (result!=BeatResult.Pending) { results[i]=result; if(result==BeatResult.Hit) hit++; else miss++; feedback.text=result==BeatResult.Hit ? "命中" : "错过"; feedbackUntil=Time.time+.65f; }
                }
                visible=visible && results[i]==BeatResult.Pending;
                marker.enabled=visible;
                if (visible)
                {
                    double lead=System.Math.Max(.001d,hitAt-showAt);
                    float t=Mathf.Clamp01((float)((hitAt-now)/lead));
                    marker.transform.localScale=Vector3.one*Mathf.Lerp(.36f,1.05f,t);
                }
            }
        }

        private void UpdateDebug(int axis)
        {
            int next=-1; for(int i=0;i<results.Length;i++) if(results[i]==BeatResult.Pending) { next=i; break; }
            double targetTime=next<0 ? 0d : cueSchedule.HitTimes[next];
            string target=next<0 ? "无" : double.IsInfinity(targetTime) ? "等待地下排程" :
                $"{targetTime:0.00}s / 距离 {Vector2.Distance(player.position+Vector2.up*.35f,config.nodes[next].position):0.00}";
            debug.text=$"DSP {clock.DspTime:0.00}  音乐 {clock.SongTime:0.00}s  下个节点 {target}  输入 {axis}  路径 {switching.Area}";
        }

        /// <summary>音频结束后结算全部未命中节点并解锁自由演奏。</summary>
        private void Complete()
        {
            finished=true; clock.Stop(); analyzer.Stop(); spectrum.Clear(); player.linearVelocity=Vector2.zero;
            for(int i=0;i<results.Length;i++) if(results[i]==BeatResult.Pending) { results[i]=BeatResult.Miss; miss++; markers[i].enabled=false; }
            ModeProgress.CompleteRhythm(hit,miss);
            ui.Panel("结算底板",0,0,650,260,new Color(.04f,.1f,.13f,.96f));
            ui.Label("结算标题",$"跑图完成   命中 {hit}   错过 {miss}",0,65,600,60,30);
            ui.Button("结算重试","重新开始",-145,-45,240,54,GameFlow.RetryGraybox);
            ui.Button("结算返回","返回模式选择",145,-45,240,54,GameFlow.OpenMenu);
        }

        private void OnDestroy() { if (actorSprite!=null) Destroy(actorSprite); }
    }
}
