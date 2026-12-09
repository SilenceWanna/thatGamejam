using System.Collections;
using UnityEngine;

namespace MEJA.V03
{
    /// <summary>在配对锚点切换地面和地下；只旋转摄像机，不旋转物理世界。</summary>
    public sealed class WorldSwitchController
    {
        private readonly MonoBehaviour host;
        private readonly TerrainProfile terrain;
        private readonly Rigidbody2D player;
        private readonly Camera camera;
        private readonly GrayboxConfig config;
        public GrayboxArea Area { get; private set; } = GrayboxArea.Surface;
        public bool IsSwitching { get; private set; }

        public WorldSwitchController(MonoBehaviour host, TerrainProfile terrain, Rigidbody2D player, Camera camera, GrayboxConfig config)
        { this.host=host; this.terrain=terrain; this.player=player; this.camera=camera; this.config=config; }

        public bool IsNearAnchor => Mathf.Abs(player.position.x-config.switchX)<=config.switchRadius &&
            Mathf.Abs(player.position.y-terrain.Height(Area,config.switchX))<=config.switchRadius;

        /// <summary>玩家靠近配对锚点并按 E 时执行一次切换。</summary>
        public bool TrySwitch()
        {
            if (IsSwitching || !IsNearAnchor) return false;
            host.StartCoroutine(Switch()); return true;
        }

        /// <summary>关闭角色模拟、切换碰撞路径并移动至配对锚点，再恢复物理。</summary>
        private IEnumerator Switch()
        {
            IsSwitching=true; player.linearVelocity=Vector2.zero; player.simulated=false;
            GrayboxArea next=Area==GrayboxArea.Surface ? GrayboxArea.Underground : GrayboxArea.Surface;
            terrain.ShowArea(next);
            player.position=new Vector2(config.switchX,terrain.Height(next,config.switchX)+.03f);
            Physics2D.SyncTransforms();
            Quaternion from=camera.transform.rotation;
            Quaternion to=Quaternion.Euler(0,0,next==GrayboxArea.Surface ? 0f : 180f);
            Vector3 start=camera.transform.position;
            Vector3 end=new Vector3(start.x,terrain.Height(next,config.switchX)+config.rhythmCameraHeight,start.z);
            float elapsed=0f;
            while (elapsed<.45f)
            {
                elapsed+=Time.deltaTime; float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(elapsed/.45f));
                camera.transform.rotation=Quaternion.Slerp(from,to,t); camera.transform.position=Vector3.Lerp(start,end,t);
                yield return null;
            }
            camera.transform.rotation=to; camera.transform.position=end;
            Area=next; player.simulated=true; IsSwitching=false;
        }
    }
}
