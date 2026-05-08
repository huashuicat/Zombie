using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainTowerObject : MonoBehaviour
{
    private int hp;
    private int maxHP;

    private bool isDead; //是否死亡

    //能够被敌人快速知道位置，需要单例模式
    private static MainTowerObject instance;
    public static MainTowerObject Instance => instance;

    private void Awake()
    {
        if(instance == null)
            instance = this;
    }

    public void UpdateHP(int hp, int maxHP)
    {
        this.hp = hp;
        this.maxHP = maxHP;
        //更新游戏面板的血条
        UIManager.Instance.GetPanel<GamePanel>().UpdataHp(hp, maxHP);
    }

    public void Wound(int damage)
    {
        if (isDead)
            return;
        hp -= damage;
        if (hp <= 0)
        {
            isDead = true;
            hp = 0;
            //游戏结束，显示结束面板
            GameOverPanel panel = UIManager.Instance.ShowPanel<GameOverPanel>();
            //失败奖励金币是玩家金币的一半
            panel.InitInfo((int)(GameLevelMgr.Instance.player.money*0.5f+10),false);
            
        }
        UpdateHP(hp, maxHP);
    }

    //过场景删除instance
    private void OnDestroy()
    {
        instance = null;
    }
}
