using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerObject : MonoBehaviour
{
    public Transform head;  //炮台头部 用于旋转 指向目标
    public Transform firePoint; //开火点 释放攻击特效的位置

    private TowerInfo info; //塔的关联数据
    private MonsterObject targerObj;  //攻击目标
    private List<MonsterObject> targerObjs; //群体攻击的目标
    private float nowTime; //当前时间 用于计算攻击间隔

    private Vector3 monsterPos; //怪物位置 用于炮台旋转

    private void Start()
    {
        //测试使用第一条塔数据进行初始化，正式使用时会根据关卡数据进行初始化
        //InitInfo(GameDataMgr.Instance.towerInfoList[6]); 
    }

    /// <summary>
    /// 初始化塔的数据
    /// </summary>
    /// <param name="info"></param>
    public void InitInfo(TowerInfo info)
    {
        this.info = info;
    }

    void Update()
    {
        //单体攻击
        if(info.type == 1)
        {
            if(targerObj == null || targerObj.isDead
            || Vector3.Distance(this.transform.position, targerObj.transform.position) > info.atkRange)
            {
                //寻找攻击目标
                targerObj = GameLevelMgr.Instance.FindTarget(transform.position, info.atkRange);
            }
            
            //没有找到目标 炮台不旋转
            if (targerObj == null)
                return;

            //得到怪物位置，偏移Y的目标是希望 炮台头部不要上下倾斜
            monsterPos = targerObj.transform.position;
            monsterPos.y = head.position.y; //保持炮台水平旋转
            //旋转炮台头部 指向目标
            head.rotation = Quaternion.Slerp(head.rotation, Quaternion.LookRotation(monsterPos - head.position), info.roundSpeed * Time.deltaTime);

            //判断两个对象之间的角度是否小于一定范围，并且满足攻击间隔
            if(Vector3.Angle(head.forward, monsterPos-head.transform.position)<5
                && Time.time-nowTime >= info.offsetTime)
            {
                //让怪物受伤
                targerObj.TakeDamage(info.atk);
                //播放音效
                GameDataMgr.Instance.PlaySound("sound/big_spaceship_flying");
                //添加攻击特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(info.eff), firePoint.position, firePoint.rotation * Quaternion.Euler(90, 0, 0));
                Destroy(effObj, 0.3f);  //延时移除特效对象
                nowTime = Time.time;
            }
        }
        //群体攻击
        else
        {
            targerObjs = GameLevelMgr.Instance.FindTargets(transform.position, info.atkRange);
            if(targerObjs.Count >0 && Time.time-nowTime >= info.offsetTime)
            {
                //添加攻击特效
                GameObject effObj = Instantiate(Resources.Load<GameObject>(info.eff), this.transform.position, this.transform.rotation);
                Destroy(effObj, 0.3f);  //延时移除特效对象
                //让所有目标受伤
                for(int i = 0; i< targerObjs.Count; i++)
                {
                    targerObjs[i].TakeDamage(info.atk);
                }
                nowTime = Time.time;
            }
        }
    }
}
