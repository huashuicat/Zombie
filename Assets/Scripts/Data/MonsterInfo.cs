using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterInfo
{
    public int id;  //编号
    public string res;  //预制体模型
    public string animator;  //动画状态机
    public int atk;   //攻击力
    public float moveSpeed;  //移动速度
    public float roundSpeed; //旋转速度
    public int hp;  //血量
    public float atkOffst;  //攻击间隔
}
