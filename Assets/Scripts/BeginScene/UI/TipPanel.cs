using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TipPanel : BasePanel
{
    public Button btnSure;
    public TextMeshProUGUI textContent;

    public override void Init()
    {
        btnSure.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<TipPanel>(false);
            GamePanel gamePanel = UIManager.Instance.GetPanel<GamePanel>();
            if (gamePanel != null)
            {
                gamePanel.ResumeFromTip();
            }
        });
    }

    /// <summary>
    /// 改变提示内容的方法
    /// </summary>
    /// <param name="info"></param>
    public void ChangeInfo(string info)
    {
        textContent.text = info;
    }
}
