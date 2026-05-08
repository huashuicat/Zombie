using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MonsterObject : MonoBehaviour
{
    private Animator animator; //动画状态机
    private NavMeshAgent agent; //寻路代理组件

    private MonsterInfo monsterInfo;  // 记录不会改变的一些数据
    private int hp;  //当前血量
    public bool isDead = false; //是否死亡

    private float frontTime;  // 上次攻击的时间

    private void Awake()
    {
        animator = this.GetComponent<Animator>();
        agent = this.GetComponent<NavMeshAgent>();
    }

    public void InitInfo(MonsterInfo info)
    {
        monsterInfo = info;
        hp = info.hp;  //血量会在游戏中变化，拿出来用变量记录
        // 加载状态机
        animator.runtimeAnimatorController = Resources.Load<RuntimeAnimatorController>(info.animator);
        agent.speed = info.moveSpeed;  //初始化移动速度
        agent.acceleration = info.moveSpeed;  //加速度和移动速度一样快，直接是匀速不会先慢后快
        agent.angularSpeed = info.roundSpeed;  //旋转速度

    }

    //受伤
    public void TakeDamage(int damage)
    {
        if (isDead)
            return;
        if (!isDead)
        {
            hp -= damage;
            //播放受伤动画
            animator.SetTrigger("Wound");
            if (hp <= 0)
            {
                hp = 0;
                Dead();
            }
            else
            {
                GameDataMgr.Instance.PlaySound("sound/move"); //播放音效
            }
        }
    }
    //死亡
    public void Dead()
    {
        isDead = true;
        agent.isStopped = true;  //停止移动
        animator.SetBool("Dead", true);  //播放死亡动画
        // 播放音效
        // 加钱 之后通过关卡管理类 来管理游戏中的对象通过它来让玩家加钱
        GameLevelMgr.Instance.player.AddMoney(100);
    }

    //怪物死亡后会调用的事件
    public void DeadEvent()
    {
        //处理怪物死亡后的销毁，通过关卡管理器处理
        //GameLevelMgr.Instance.ChangeNowMonsterNum(-1);
        GameLevelMgr.Instance.RemoveMonster(this); ////将怪物从列表里移除
        Destroy(this.gameObject, 2f);

        GameDataMgr.Instance.PlaySound("sound/explosion"); //播放对应的音效

        //检测是否游戏胜利
        if (GameLevelMgr.Instance.CheckOver())
        {
            //显示胜利的游戏结束面板，奖励金币
            GameOverPanel panel = UIManager.Instance.ShowPanel<GameOverPanel>();
            panel.InitInfo(GameLevelMgr.Instance.player.money, true);
            
        }
    }

    //出生后移动 寻路组件
    public void BornOver()
    {
        //利用寻路组件得到主塔的位置，移动过去
        agent.SetDestination(MainTowerObject.Instance.transform.position);
        //播放移动动画
        animator.SetBool("Run", true);
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }
        //速度为0停止播放移动动画，否则播放
        animator.SetBool("Run", agent.velocity != Vector3.zero);
        if(Vector3.Distance(this.transform.position, MainTowerObject.Instance.transform.position) <= 5 
            && Time.time- frontTime >= monsterInfo.atkOffst)
        {
            frontTime = Time.time;
            //agent.speed = 0;
            animator.SetTrigger("Atk");
        }
    }

    //怪物攻击时会调用的事件
    public void AtkEvent()
    {
        // 范围检测 得到怪物面前1米内球体内的MainTower层的碰撞体
        Collider[] colliders = Physics.OverlapSphere(transform.position + transform.forward + transform.up, 1, 1 << LayerMask.NameToLayer("MainTower"));

        GameDataMgr.Instance.PlaySound("sound/enemy0_down"); //播放对应的音效

        for (int i = 0; i< colliders.Length; i++)
        {
            if (colliders[i].gameObject == MainTowerObject.Instance.gameObject)
            {
                //主塔受到伤害
                MainTowerObject.Instance.Wound(monsterInfo.atk);
            }
        }
    }
}
