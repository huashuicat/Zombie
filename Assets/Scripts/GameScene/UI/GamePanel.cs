using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePanel : BasePanel
{
    public static bool IsPause { get; private set; }
    public Image imgHP;
    public float HPw = 700;  //血条前景的宽
    public TextMeshProUGUI txtHP;  //血条上的数字

    public TextMeshProUGUI txtWave;  //怪物波数
    public TextMeshProUGUI txtMoney; //金币
    public Button btnQuit; //退出按钮

    public Transform botTrans; //下方造塔组合控件的父对象 用于控制显隐

    // 管理3个复合控件
    public List<TowerBtn> towerBtns = new List<TowerBtn>();

    private TowerPoint nowSelTowerPoint; //当前选中的造塔点
    private bool checkInput = false;  //用来标识是否检测造塔输入的
    private bool isPause = false; //是否暂停
    private GameObject pausePanel; //暂停界面

    public override void Init()
    {
        btnQuit.onClick.AddListener(() =>
        {
            ResumeGame();
            //因为canvas过场景不移除，所以要隐藏自己
            UIManager.Instance.HidePanel<GamePanel>();
            // 退出游戏场景，回到开始界面
            SceneManager.LoadScene("BeginScene");
            //其他

        });

        // 隐藏下方和造塔相关的ui
        botTrans.gameObject.SetActive(false);
        CreatePausePanel();

        //锁定鼠标
        Cursor.lockState = CursorLockMode.Confined;
    }

    /// <summary>
    /// 更新血量的方法
    /// </summary>
    /// <param name="nowHP">当前血量</param>
    /// <param name="maxHP">最大血量</param>
    public void UpdataHp(float nowHP, float maxHP)
    {
        txtHP.text = nowHP + "/" + maxHP;
        //更新血条长度
        (imgHP.transform as RectTransform).sizeDelta = new Vector2(nowHP/maxHP*HPw, 50);
    }

    /// <summary>
    /// 更新怪物波数
    /// </summary>
    /// <param name="nowWave">当前波数</param>
    /// <param name="maxWave">最大波数</param>
    public void UpdataWave(int nowWave, int maxWave)
    {
        txtWave.text = nowWave + "/" + maxWave;
    }

    /// <summary>
    /// 更新金币数量
    /// </summary>
    /// <param name="money">获得的金币数量</param>
    public void UpdateMoney(int money)
    {
        txtMoney.text = money.ToString();
    }

    /// <summary>
    /// 更新当前选中的造塔点界面的变化
    /// </summary>
    /// <param name="point"></param>
    public void UpdateSelTower(TowerPoint point)
    {
        nowSelTowerPoint = point;

        if(nowSelTowerPoint == null)
        {
            checkInput = false;
            //隐藏下方造塔按钮
            botTrans.gameObject.SetActive(false);
        }
        else
        {
            checkInput = true;
            //显示下方造塔按钮
            botTrans.gameObject.SetActive(true);
            //如果没有造过塔
            if (nowSelTowerPoint.nowTowerInfo == null)
            {
                for (int i = 0; i < towerBtns.Count; i++)
                {
                    towerBtns[i].gameObject.SetActive(true);
                    towerBtns[i].InitInfo(nowSelTowerPoint.chooseIDs[i], "数字键" + (i + 1));

                }
            }
            //如果造过塔
            else
            {
                for (int i = 0; i < towerBtns.Count; i++)
                {
                    towerBtns[i].gameObject.SetActive(false);
                }
                towerBtns[1].gameObject.SetActive(true);
                towerBtns[1].InitInfo(nowSelTowerPoint.nowTowerInfo.next, "空格键");
            }
        }

    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.F) && UIManager.Instance.GetPanel<GameOverPanel>() == null && UIManager.Instance.GetPanel<TipPanel>() == null)
        {
            SetPause(!isPause);
        }

        if (isPause)
            return;

        //用于造塔点，键盘输入，造塔

        if (!checkInput)
            return;

        //造塔点为空，造塔
        if(nowSelTowerPoint.nowTowerInfo == null)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[0]);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[1]);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.chooseIDs[2]);
            }
        }
        //不为空，升级塔
        else
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                nowSelTowerPoint.CreateTower(nowSelTowerPoint.nowTowerInfo.next);
            }
            
        }
    }
    private void CreatePausePanel()
    {
        if (pausePanel != null)
            return;

        pausePanel = new GameObject("PausePanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        pausePanel.transform.SetParent(transform, false);
        pausePanel.transform.SetAsLastSibling();

        RectTransform pauseRect = pausePanel.transform as RectTransform;
        pauseRect.anchorMin = Vector2.zero;
        pauseRect.anchorMax = Vector2.one;
        pauseRect.offsetMin = Vector2.zero;
        pauseRect.offsetMax = Vector2.zero;

        Image bg = pausePanel.GetComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.65f);

        GameObject titleObj = CreateText("TxtPauseTitle", "游戏暂停", 52, TextAlignmentOptions.Center);
        titleObj.transform.SetParent(pausePanel.transform, false);
        RectTransform titleRect = titleObj.transform as RectTransform;
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.anchoredPosition = new Vector2(0, 190);
        titleRect.sizeDelta = new Vector2(360, 80);

        Button btnContinue = CreateButton("BtnContinue", "继续游戏", new Vector2(0, 40));
        btnContinue.onClick.AddListener(() =>
        {
            SetPause(false);
        });

        Button btnBack = CreateButton("BtnBackBegin", "返回主界面", new Vector2(0, -110));
        btnBack.onClick.AddListener(() =>
        {
            ResumeGame();
            UIManager.Instance.HidePanel<GamePanel>();
            GameLevelMgr.Instance.ClearInfo();
            SceneManager.LoadScene("BeginScene");
        });

        pausePanel.SetActive(false);
    }

    private GameObject CreateText(string objName, string content, int fontSize, TextAlignmentOptions alignment)
    {
        GameObject textObj = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        TextMeshProUGUI text = textObj.GetComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        if (txtHP != null && txtHP.font != null)
            text.font = txtHP.font;
        text.color = Color.white;
        text.alignment = alignment;
        return textObj;
    }

    private Button CreateButton(string objName, string content, Vector2 anchoredPosition)
    {
        GameObject buttonObj = new GameObject(objName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObj.transform.SetParent(pausePanel.transform, false);

        RectTransform buttonRect = buttonObj.transform as RectTransform;
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = anchoredPosition;
        buttonRect.sizeDelta = new Vector2(300, 100);

        Image buttonImage = buttonObj.GetComponent<Image>();
        buttonImage.color = new Color(0.9f, 0.9f, 0.9f, 0.95f);

        Button button = buttonObj.GetComponent<Button>();

        GameObject textObj = CreateText("Text", content, 50, TextAlignmentOptions.Center);
        textObj.transform.SetParent(buttonObj.transform, false);
        RectTransform textRect = textObj.transform as RectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
        textObj.GetComponent<TextMeshProUGUI>().color = Color.black;

        return button;
    }

    public void PauseForTip()
    {
        SetPause(true, false);
    }

    public void ResumeFromTip()
    {
        if (isPause && (pausePanel == null || !pausePanel.activeSelf))
            SetPause(false);
    }

    private void SetPause(bool pause)
    {
        SetPause(pause, true);
    }

    private void SetPause(bool pause, bool showPausePanel)
    {
        isPause = pause;
        IsPause = isPause;
        Time.timeScale = isPause ? 0 : 1;
        if (pausePanel != null)
            pausePanel.SetActive(isPause && showPausePanel);
        Cursor.lockState = isPause ? CursorLockMode.None : CursorLockMode.Confined;
    }

    private void ResumeGame()
    {
        if (!isPause)
            Time.timeScale = 1;
        else
            SetPause(false);
    }

    private void OnDestroy()
    {
        IsPause = false;
        Time.timeScale = 1;
    }
}