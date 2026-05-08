using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 组合控件 方便控制造塔相关和UI的更新逻辑
/// </summary>
public class TowerBtn : MonoBehaviour
{
    public Image imgPic;  //塔的图片
    public TextMeshProUGUI txtTip; //提示
    public TextMeshProUGUI txtMoney; //建造塔的花费

    public void InitInfo(int id, string inputStr)
    {
        TowerInfo info = GameDataMgr.Instance.towerInfoList[id-1];
        imgPic.sprite = Resources.Load<Sprite>(info.imgRes);
        txtMoney.text = "￥" + info.money;
        txtTip.text = inputStr;

        if (info.money > GameLevelMgr.Instance.player.money)
        {
            txtMoney.text = "金币不足";
        }
    }

}
