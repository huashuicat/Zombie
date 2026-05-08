using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverPanel : BasePanel
{
    public TextMeshProUGUI txtTitle;
    public TextMeshProUGUI txtMoney;
    public Button btnSure;

    public override void Init()
    {
        btnSure.onClick.AddListener(() =>
        {
            //隐藏面板
            UIManager.Instance.HidePanel<GamePanel>();
            UIManager.Instance.HidePanel<GameOverPanel>();
            GameLevelMgr.Instance.ClearInfo(); //清空数据
            //切换场景
            SceneManager.LoadScene("BeginScene");
        });
    }

    public void InitInfo(int money, bool isWin)
    {
        txtTitle.text = isWin ? "胜利" : "失败";
        txtMoney.text = "￥" + money;
        //将得到的金币添加到玩家拥有的金币里，并保存
        GameDataMgr.Instance.playerData.haveMoney += money;
        GameDataMgr.Instance.SavePlayerData();
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //解锁鼠标
        Cursor.lockState = CursorLockMode.None;
    }

}
