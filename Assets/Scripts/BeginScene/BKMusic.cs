using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;
    public static BKMusic Instance => instance;

    private AudioSource bkSource;
    private void Awake()
    {
        instance = this;

        bkSource = this.GetComponent<AudioSource>();

        //通过数据设置音乐大小和开关
        MusicData data = GameDataMgr.Instance.musicData;
        MusicIsOpen(data.musicOpen);
        ChangeValue(data.musicValue);
    }

    //是否打开音乐
    public void MusicIsOpen(bool isOpen)
    {
        bkSource.mute = !isOpen;  //不静音，即打开音乐
    }
    //改变音乐大小
    public void ChangeValue(float v)
    {
        bkSource.volume = v;
    }
}
