using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 玩家数据
/// </summary>
public class PlayerData
{
    public int haveMoney = 100;  //玩家的金钱
    public List<int> buyHero = new List<int>(); //购买的角色
}
