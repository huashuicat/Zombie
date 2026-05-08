using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine;

public class TowerInfo
{
    public int id;
    public string name;
    public int money;  //建造塔需要的金钱
    public int atk;
    public int atkRange;  //攻击范围
    public float offsetTime; //攻击间隔时间
    public int next;  //塔升级后的id
    public string imgRes; //塔的图片资源路径
    public string res; //塔的预制体路径
    public int type; // 塔的种类
    public string eff; //攻击特效的路径
    public int roundSpeed; //塔头旋转速度
}
