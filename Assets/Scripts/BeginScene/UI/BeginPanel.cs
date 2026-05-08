using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BeginPanel:BasePanel
{
    public Button btnStart;  //开始按钮
    public Button btnSetting; //设置按钮
    public Button btnAbout;  //关于按钮
    public Button btnQuit; //退出按钮

    public override void Init()
    {
        btnStart.onClick.AddListener(() =>
        {
            //播放摄像机左转动画 显示选角面板 隐藏自己 
            Camera.main.GetComponent<CameraAnimator>().TurnLeft(() =>
            {
                //print("显示选角面板");
                UIManager.Instance.ShowPanel<ChooseHeroPanel>();
            });

            UIManager.Instance.HidePanel<BeginPanel>();
        });

        btnSetting.onClick.AddListener(() =>
        {
            //打开设置面板
            UIManager.Instance.ShowPanel<SettingPanel>();
        });

        btnAbout.onClick.AddListener(() =>
        {
            //打开关于面板
        });

        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }

}
