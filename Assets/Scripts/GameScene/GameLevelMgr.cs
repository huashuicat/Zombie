using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameLevelMgr
{
    private static GameLevelMgr instance = new GameLevelMgr();
    public static GameLevelMgr Instance => instance;

    public PlayerObject player;
    private List<MonsterPoint> points = new List<MonsterPoint>(); //用于记录出怪点的列表
    private int maxWaveNum = 0; // 最大波数
    private int nowWaveNum = 0; // 还有多少波

    //private int nowMonsterNum = 0; //当前场景中的怪的数量
    //使用列表记录场景中的怪物
    public List<MonsterObject> monsterList = new List<MonsterObject>();

    private GameLevelMgr()
    {

    }
    
    /// <summary>
    /// 进行初始化，切换到游戏场景时动态创建玩家角色
    /// </summary>
    public void InitInfo(SceneInfo info)
    {
        //显示游戏面板
        GamePanel gamePanel = UIManager.Instance.ShowPanel<GamePanel>();

        //创建玩家
        //获取当前选择的角色数据
        RoleInfo roleInfo = GameDataMgr.Instance.nowSelRole; 
        //获取动态创建玩家角色的位置
        Transform heroBornPos = GameObject.Find("HeroBornPos").transform; 
        //实例化玩家预设体
        GameObject heroObj = GameObject.Instantiate(Resources.Load<GameObject>(roleInfo.res), heroBornPos.position, heroBornPos.rotation);

        //对玩家进行初始化
        player = heroObj.GetComponent<PlayerObject>(); //获取脚本
        player.InitPlayerInfo(roleInfo.atk, info.money); //初始化玩家基础属性

        //让摄像机动态看向玩家预设体
        Camera.main.GetComponent<CameraMove>().SetTarget(heroObj.transform);

        //初始化主塔的血量
        MainTowerObject.Instance.UpdateHP(info.towerHp, info.towerHp);

        gamePanel.PauseForTip();
        TipPanel tipPanel = UIManager.Instance.ShowPanel<TipPanel>();
        tipPanel.ChangeInfo("你的目标是保护旁边的主塔，wasd控制移动，shift翻滚，造塔点可以造塔，f建暂停");
    }

    //用于记录出怪点的方法
    public void AddMonsterPoints(MonsterPoint obj)
    {
        points.Add(obj);
    }

    //更新一共有多少波怪
    public void UpdateMaxWaveNum(int num)
    {
        maxWaveNum += num;
        nowWaveNum = maxWaveNum;
        //在游戏界面更新
        UIManager.Instance.GetPanel<GamePanel>().UpdataWave(nowWaveNum, maxWaveNum);
    }

    //更新当前还剩多少波数
    public void UpdateNowWaveNum(int num)
    {
        nowWaveNum -= num;
        //在游戏界面更新
        UIManager.Instance.GetPanel<GamePanel>().UpdataWave(nowWaveNum, maxWaveNum);
    }

    /// <summary>
    /// 检测是否胜利，出怪点的怪全部出完
    /// </summary>
    /// <returns></returns>
    public bool CheckOver()
    {
        for(int i = 0; i<points.Count; i++)
        {
            //检测是否还有出怪点的怪没出完
            if (!points[i].CheckOver())
            {
                return false;
            } 
        }
        if(monsterList.Count > 0)
            return false;

        //Debug.Log("游戏胜利！！！"); //测试用
        return true;
    }

    ///// <summary>
    ///// 更新当前场景中的怪物数量
    ///// </summary>
    ///// <param name="num"></param>
    //public void ChangeNowMonsterNum(int num)
    //{
    //    nowMonsterNum += num;
    //}

    /// <summary>
    /// 添加怪物到列表中，怪物出生时会调用这个方法
    /// </summary>
    /// <param name="obj"></param>
    public void AddMonster(MonsterObject obj)
    {
        monsterList.Add(obj);
    }

    /// <summary>
    /// 删除怪物，怪物死亡时会调用这个方法
    /// </summary>
    /// <param name="obj"></param>
    public void RemoveMonster(MonsterObject obj)
    {
        monsterList.Remove(obj);
    }

    public MonsterObject FindTarget(Vector3 pos, int range)
    {
        for(int i = 0; i < monsterList.Count; i++)
        {
            //在怪物列表中找到满足距离条件的怪物 返回出去 用于塔攻击
            if (!monsterList[i].isDead && Vector3.Distance(pos, monsterList[i].transform.position) <= range)
            {
                return monsterList[i];
            }
        }
        return null;
    }

    public List<MonsterObject> FindTargets(Vector3 pos, int range)
    {
        List<MonsterObject> list = new List<MonsterObject>();
        //寻找满足条件的所有怪物，保存在列表中
        for (int i = 0; i < monsterList.Count; i++)
        {
            if (!monsterList[i].isDead && Vector3.Distance(pos, monsterList[i].transform.position) <= range)
            {
                list.Add(monsterList[i]);
            }
        }
        return list;
    }

    /// <summary>
    /// 给外部调用的方法--清空数据
    /// </summary>
    public void ClearInfo()
    {
        player = null;
        monsterList.Clear();
        maxWaveNum = nowWaveNum = 0;
        points.Clear();
    }
}
