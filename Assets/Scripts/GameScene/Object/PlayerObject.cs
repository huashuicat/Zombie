using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObject : MonoBehaviour
{
    //玩家属性的初始化
    private int atk;  //攻击力
    public int money; //游戏内金币

    private float roundSpeed = 120; //旋转速度

    private Animator animator;

    public Transform firePoint;  //拿枪角色的开火点

    // Start is called before the first frame update
    void Start()
    {
        // 获取Animator组件
        animator = this.gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (GamePanel.IsPause)
            return;

        // 设置Animator的HSpeed和VSpeed
        //移动动作的变换由于动作有位移 我们也应用了动作的位移
        //所以只要改变这两个值 就会有动作的变化和速度的变化
        animator.SetFloat("HSpeed", Input.GetAxis("Horizontal"));
        animator.SetFloat("VSpeed", Input.GetAxis("Vertical"));
        //旋转
        this.transform.Rotate(Vector3.up, Input.GetAxis("Mouse X") * roundSpeed * Time.deltaTime);

        //实现下蹲，按下左CTRL下蹲，抬起取消下蹲
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            animator.SetLayerWeight(1, 1);
        }
        else if(Input.GetKeyUp(KeyCode.LeftControl))
        {
            animator.SetLayerWeight(1, 0);
        }

        //翻滚
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            animator.SetTrigger("Roll");
        }

        //开火
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("Fire");
        }
    }

    /// <summary>
    /// 初始化玩家属性的方法
    /// </summary>
    /// <param name="atk"></param>
    /// <param name="money"></param>
    public void InitPlayerInfo(int atk, int money)
    {
        this.atk = atk;
        this.money = money;
        //更新面板的金币数量
        UpdateMoney();
    }

    /// <summary>
    /// 专门处理小刀这类武器的伤害检测事件
    /// </summary>
    public void KnifeEvent()
    {
        //检测面前半径为1的球体内是否有Moster层的碰撞体 范围检测
        Collider[] colliders = Physics.OverlapSphere(this.transform.position+this.transform.forward+this.transform.up, 1, 1 << LayerMask.NameToLayer("Monster"));

        GameDataMgr.Instance.PlaySound("sound/out_porp"); //播放对应的音效

        for(int i = 0; i<colliders.Length; i++)
        {
            //得到碰撞到的怪物脚本，造成伤害
            MonsterObject monster = colliders[i].gameObject.GetComponent<MonsterObject>();
            if(monster != null && !monster.isDead)
            {
                //添加打击特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
                effObj.transform.position = colliders[i].transform.position+colliders[i].transform.up*1;
                effObj.transform.rotation = Quaternion.LookRotation(colliders[i].transform.forward);
                Destroy(effObj, 1); //1秒后销毁特效对象

                monster.TakeDamage(atk);
                break;
            }
        }
    }

    /// <summary>
    /// 专门处理枪械这类武器的伤害检测事件
    /// </summary>
    public void ShootEvent()
    {
        //检测枪口前方1000单位距离有没有Monster层的物体 射线检测 RaycastAll返回射线击中的所有敌人
        // 将射线起点向下微调，避免射线过高而无法命中目标
        RaycastHit[] hits = Physics.RaycastAll(firePoint.position + Vector3.down * 0.2f, transform.forward, 1000, 1 << LayerMask.NameToLayer("Monster"));

        GameDataMgr.Instance.PlaySound("sound/bullet");//播放对应的音效

        for (int i = 0; i < hits.Length; i++)
        {
            //得到射线击中的所有怪物脚本，造成伤害
            MonsterObject monster = hits[i].collider.gameObject.GetComponent<MonsterObject>();
            if (monster != null && !monster.isDead)
            {
                //添加打击特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(GameDataMgr.Instance.nowSelRole.hitEff));
                effObj.transform.position = hits[i].point;
                effObj.transform.rotation = Quaternion.LookRotation(hits[i].normal);
                Destroy(effObj,1); //1秒后销毁特效对象

                monster.TakeDamage(atk);
                break;
            }
        }
    }

    public void UpdateMoney()
    {
        //更新面板的金币数，下面这行的UpdateMoney是GamePanel脚本里的，与这里的UpdateMoney同名
        UIManager.Instance.GetPanel<GamePanel>().UpdateMoney(money);
    }

    /// <summary>
    /// 提供给外部加钱的方法
    /// </summary>
    /// <param name="money"></param>
    public void AddMoney(int money)
    {
        //加钱
        this.money += money;
        UpdateMoney();
    }
}
