using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerPoint : MonoBehaviour
{
    private GameObject towerObj = null; //当前点位上放置的炮台对象
    public TowerInfo nowTowerInfo = null; //当前点位上炮台的关联数据

    public List<int> chooseIDs; //游戏面板下方的炮台ID列表

    /// <summary>
    /// 造塔的方法
    /// </summary>
    /// <param name="id"></param>
    public void CreateTower(int id)
    {
        TowerInfo info = GameDataMgr.Instance.towerInfoList[id-1];
        //金币不够，不能造塔
        if (info.money > GameLevelMgr.Instance.player.money)
            return;
        //造塔减去对应金币
        GameLevelMgr.Instance.player.AddMoney(-info.money); 

        //造塔
        if(towerObj != null)
        {
            Destroy(towerObj);
            towerObj = null;
        }
        //实例化塔
        towerObj = Instantiate(Resources.Load<GameObject>(info.res), transform.position, Quaternion.identity);
        //初始化塔
        towerObj.GetComponent<TowerObject>().InitInfo(info);

        nowTowerInfo = info;  //记录当前塔的数据
        
        //造完塔更新造塔界面
        if(nowTowerInfo.next != 0)
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(this);
        }
        else
        {
            UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(null);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (nowTowerInfo != null && nowTowerInfo.next == 0)
            return;
        UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(this);
    }

    private void OnTriggerExit(Collider other)
    {
        //如果不希望造塔界面显示，可以传空值
        UIManager.Instance.GetPanel<GamePanel>().UpdateSelTower(null);
    }
}
