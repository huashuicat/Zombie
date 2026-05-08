using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ChooseHeroPanel : BasePanel
{
    public Button btnStart;
    public Button btnReturn;
    public Button btnLeft;
    public Button btnRight;  
    public Button btnUnlock;  //解锁角色的按钮
    public TextMeshProUGUI txtUnlock;   //解锁角色需要的金币
    public TextMeshProUGUI txtHeroTip; //角色称呼
    public TextMeshProUGUI txtMoney;  //玩家金币

    private Transform heroPos; //角色预制体被创建在场景中的位置
    
    private GameObject heroObj; //当前场景显示的角色对象
    private RoleInfo nowRoleData; //当前的角色数据
    private int nowIndex;   //当前使用数据的索引

    public override void Init()
    {
        heroPos = GameObject.Find("HeroPos").transform;
        //更新玩家拥有的金币
        txtMoney.text = GameDataMgr.Instance.playerData.haveMoney.ToString();

        btnLeft.onClick.AddListener(() =>
        {
            --nowIndex;
            if(nowIndex < 0)
            {
                nowIndex = GameDataMgr.Instance.roleInfoList.Count - 1;
            }
            //加载角色模型
            ChangeHero();
        });

        btnRight.onClick.AddListener(() =>
        {
            ++nowIndex;
            if (nowIndex > GameDataMgr.Instance.roleInfoList.Count - 1)
            {
                nowIndex = 0;
            }
            //加载角色模型
            ChangeHero();
        });

        btnStart.onClick.AddListener(() =>
        {
            //记录选择的角色数据，在之后的场景中创建
            GameDataMgr.Instance.nowSelRole = nowRoleData;
            //显示场景选择面板，隐藏自己
            UIManager.Instance.ShowPanel<ChooseScenePanel>();
            UIManager.Instance.HidePanel<ChooseHeroPanel>();
        });

        btnReturn.onClick.AddListener(() =>
        {
            UIManager.Instance.HidePanel<ChooseHeroPanel>(); 
            Camera.main.GetComponent<CameraAnimator>().TurnRight(() =>
            {
                UIManager.Instance.ShowPanel<BeginPanel>();
            });
            
        });

        btnUnlock.onClick.AddListener(() =>
        {
            PlayerData data = GameDataMgr.Instance.playerData; //获取玩家数据
            // 可以购买
            if(data.haveMoney >= nowRoleData.lockMoney)
            {
                data.haveMoney -= nowRoleData.lockMoney;  //现有金币减去花费金币
                txtMoney.text = data.haveMoney.ToString(); //更新面板的金币
                
                data.buyHero.Add(nowRoleData.id);  //将购买的角色id添加进已购买的列表中
                GameDataMgr.Instance.SavePlayerData();  //保存数据

                UpdataLockBtn();  //更新按钮

                // 显示提示面板提示购买成功
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("购买成功");
            }
            else
            {
                // 显示提示面板提示购买失败
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("金币不足，购买失败");
            }
        });

        ChangeHero();
    }

    /// <summary>
    /// 更新角色
    /// </summary>
    private void ChangeHero()
    {
        if(heroObj != null)
        {
            Destroy(heroObj);
            heroObj = null;
        }

        //根据索引获取角色数据
        nowRoleData = GameDataMgr.Instance.roleInfoList[nowIndex];
        //实例化角色到场景中
        heroObj = Instantiate(Resources.Load<GameObject>(nowRoleData.res), heroPos.position, heroPos.rotation);
        txtHeroTip.text = nowRoleData.tips;
        //现在在对象上挂载了PlayerObject脚本，但这个场景不需要，所以暂时先删去
        Destroy(heroObj.GetComponent<PlayerObject>());
        //根据是否购买了角色显示解锁按钮
        UpdataLockBtn();
    }

    /// <summary>
    /// 更新解锁按钮
    /// </summary>
    private void UpdataLockBtn()
    {
        //角色未解锁(角色需要购买且玩家没有购买)，显示解锁按钮,隐藏开始按钮
        if(nowRoleData.lockMoney > 0 && !GameDataMgr.Instance.playerData.buyHero.Contains(nowRoleData.id))
        {
            txtUnlock.text = "￥" + nowRoleData.lockMoney.ToString();
            btnUnlock.gameObject.SetActive(true);
            btnStart.gameObject.SetActive(false);
        }
        else
        {
            btnUnlock.gameObject.SetActive(false);
            btnStart.gameObject.SetActive(true);
        }
    }

    public override void HideMe(UnityAction callback)
    {
        base.HideMe(callback);
        //隐藏自己时销毁角色,不销毁的话，返回后角色还在，再次点击开始又创建角色，此时会有两个角色重叠
        if (heroObj != null)
        {
            DestroyImmediate(heroObj);
            heroObj = null;
        }
    }
}
