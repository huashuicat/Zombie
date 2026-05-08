using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChooseScenePanel : BasePanel
{
    public Button btnSure;
    public Button btnReturn;
    public Button btnLeft;
    public Button btnRight;
    public Image imgScene;
    public TextMeshProUGUI txtInfo;

    private SceneInfo sceneInfo; //当前的场景数据
    private int nowIndex;  //当前数据的索引

    public override void Init()
    {
        btnLeft.onClick.AddListener(() => {
            --nowIndex;
            if(nowIndex < 0)
            {
                nowIndex = GameDataMgr.Instance.sceneInfoList.Count - 1;
            }
            ChangeImage();  //更新图片信息
        });

        btnRight.onClick.AddListener(() => {
            ++nowIndex;
            if(nowIndex > GameDataMgr.Instance.sceneInfoList.Count - 1)
            {
                nowIndex = 0;
            }
            ChangeImage();  //更新图片信息
        });

        btnSure.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManager.Instance.HidePanel<ChooseScenePanel>();
            //进入游戏场景
            //一步加载场景，场景加载完毕初始化场景关卡
            AsyncOperation ao = SceneManager.LoadSceneAsync(sceneInfo.sceneName);
            ao.completed += (obj) =>
            {
                //不这样的话，场景还没加载完就初始化场景会导致找不到角色出生点的空对象
                GameLevelMgr.Instance.InitInfo(sceneInfo);  //初始化场景关卡
            };
            
        });

        btnReturn.onClick.AddListener(() =>
        {
            //显示选角面板
            UIManager.Instance.ShowPanel<ChooseHeroPanel>();
            //隐藏自己
            UIManager.Instance.HidePanel<ChooseScenePanel>();
        });

        ChangeImage();
    }

    /// <summary>
    /// 更新显示图片资源和描述
    /// </summary>
    private void ChangeImage()
    {
        sceneInfo = GameDataMgr.Instance.sceneInfoList[nowIndex]; //获取场景数据
        imgScene.sprite = Resources.Load<Sprite>(sceneInfo.imgRes); //更新图片
        //更新描述
        txtInfo.text = "场景:" + sceneInfo.name + "\n" + "描述:" + sceneInfo.tips;
    }

}
