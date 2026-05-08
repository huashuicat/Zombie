using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MonsterPoint : MonoBehaviour
{
    public int maxWave;  //怪物波数
    public int monsterNumOneWave; //一波的怪物数量
    private int nowNum; //用于记录当前波数还有多少怪物没有被创建
    public List<int> monsterIds;  //出现的怪物的id，这样可以创建随机不同的怪
    private int nowId;  //用于记录当前波数要创建的怪物id

    public float createOffsetTime;  //单只怪物创建的时间间隔
    public float delayTime;  //每波的时间间隔
    public float firstDelayTime; //第一波的时间

    void Start()
    {
        Invoke("CreateWave", firstDelayTime);
        GameLevelMgr.Instance.AddMonsterPoints(this); //记录出怪点
        GameLevelMgr.Instance.UpdateMaxWaveNum(maxWave); //更新最大波数
    }

    /// <summary>
    /// 创建怪物波数，处理相关逻辑
    /// </summary>
    private void CreateWave()
    {
        //从怪物id里随机选一个作为这波要创建的怪物
        nowId = monsterIds[Random.Range(0, monsterIds.Count)];
        nowNum = monsterNumOneWave;  //这波还没创建的怪物数量
        CreateMonster();  //创建怪物
        --maxWave; //创建完一波怪物，波数减一
        GameLevelMgr.Instance.UpdateNowWaveNum(1); 
    }

    /// <summary>
    /// 创建怪物，处理相关逻辑
    /// </summary>
    private void CreateMonster()
    {
        // 根据id取出怪物数据
        MonsterInfo info = GameDataMgr.Instance.monsterInfoList[nowId - 1];
        //创建怪物预设体
        GameObject obj = Instantiate(Resources.Load<GameObject>(info.res), transform.position, Quaternion.identity);
        //为怪物预设体添加怪物脚本
        MonsterObject monsterObj = obj.AddComponent<MonsterObject>();
        monsterObj.InitInfo(info);
        //GameLevelMgr.Instance.ChangeNowMonsterNum(1); //让管理器的怪物数量加1
        GameLevelMgr.Instance.AddMonster(monsterObj); //记录怪物到管理器的列表里
        --nowNum;
        if(nowNum == 0)
        {
            if (maxWave > 0)
            {
                Invoke("CreateWave", delayTime);
            }
        }
        else
        {
            Invoke("CreateMonster", createOffsetTime);
        }
    }

    /// <summary>
    /// 出怪点是否出怪结束
    /// </summary>
    /// <returns></returns>
    public bool CheckOver()
    {
        return nowNum == 0 && maxWave == 0;
    }
}
