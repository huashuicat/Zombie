using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataMgr
{
    private static GameDataMgr instance = new GameDataMgr();
    public static GameDataMgr Instance => instance;

    //记录选择的角色数据 ，用于在之后的场景中创建
    public RoleInfo nowSelRole;

    public MusicData musicData;  //音乐相关数据
    public List<RoleInfo> roleInfoList; //所有角色数据
    public PlayerData playerData;  // 玩家数据
    public List<SceneInfo> sceneInfoList; //所有场景数据
    public List<MonsterInfo> monsterInfoList; //所有怪物数据
    public List<TowerInfo> towerInfoList; //所有塔数据

    private GameDataMgr()
    {
        //初始化一些默认数据
        musicData = JsonMgr.Instance.LoadData<MusicData>("MusicData");
        //初始化玩家数据
        playerData = JsonMgr.Instance.LoadData<PlayerData>("PlayerData");
        //读取角色数据
        roleInfoList = JsonMgr.Instance.LoadData<List<RoleInfo>>("RoleInfo");
        // 读取场景数据
        sceneInfoList = JsonMgr.Instance.LoadData<List<SceneInfo>>("SceneInfo");
        // 读取怪物数据
        monsterInfoList = JsonMgr.Instance.LoadData<List<MonsterInfo>>("MonsterInfo");
        // 读取塔的数据
        towerInfoList = JsonMgr.Instance.LoadData<List<TowerInfo>>("TowerInfo");
    }

    /// <summary>
    /// 存储音乐数据
    /// </summary>
    public void SaveMusicData()
    {
        JsonMgr.Instance.SaveData(musicData, "MusicData");
    }

    /// <summary>
    /// 玩家数据
    /// </summary>
    public void SavePlayerData()
    {
        JsonMgr.Instance.SaveData(playerData, "PlayerData");
    }

    /// <summary>
    /// 播放音效的方法
    /// </summary>
    /// <param name="resName"></param>
    public void PlaySound(string resName)
    {
        GameObject soundObj = new GameObject(); //创建空对象
        AudioSource ao = soundObj.AddComponent<AudioSource>(); //添加音效组件
        ao.clip = Resources.Load<AudioClip>(resName); //加载音效资源
        ao.volume = musicData.soundValue; //设置音效大小
        ao.mute = !musicData.soundOpen; //设置音效开关
        ao.Play(); //播放音效
        GameObject.Destroy(soundObj, 1); //延时1s销毁对象
    }
}
