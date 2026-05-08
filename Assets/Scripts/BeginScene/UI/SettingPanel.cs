using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : BasePanel
{
    public Button btnClose;
    public Toggle togMusic;
    public Toggle togSound;
    public Slider sliderMusic;
    public Slider sliderSound;

    public override void Init()
    {
        //初始化设置的内容，根据本地存储的数据进行初始化
        MusicData data = GameDataMgr.Instance.musicData;
        //初始化开关控件
        togMusic.isOn = data.musicOpen;
        togSound.isOn = data.soundOpen;
        //初始化音乐音效大小
        sliderMusic.value = data.musicValue;
        sliderSound.value = data.soundValue;

        btnClose.onClick.AddListener(() =>
        {
            //退出前保存设置面板的数据
            GameDataMgr.Instance.SaveMusicData();

            //点击叉号，隐藏自己
            UIManager.Instance.HidePanel<SettingPanel>();
            
        });
        
        togMusic.onValueChanged.AddListener((v) =>
        {
            //让背景音乐开或关
            BKMusic.Instance.MusicIsOpen(v);
            //记录音乐开关的数据
            GameDataMgr.Instance.musicData.musicOpen = v;
        });

        togSound.onValueChanged.AddListener((v) =>
        {
            
            //记录音效开关的数据 音效不用一直播放，只在该播放的地方播放
            GameDataMgr.Instance.musicData.soundOpen = v;
        });

        sliderMusic.onValueChanged.AddListener((v) =>
        {
            //改变音乐大小
            BKMusic.Instance.ChangeValue(v);
            //记录数据
            GameDataMgr.Instance.musicData.musicValue = v;
        });

        sliderSound.onValueChanged.AddListener((v) =>
        {
            //记录数据
            GameDataMgr.Instance.musicData.soundValue = v;
        });
    }
}
