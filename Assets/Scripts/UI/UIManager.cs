using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;

    // 用于存储面板信息的字典,键为面板名字，值为面板信息
    private Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    // 获取canvas对象，面板的父对象
    private Transform canvasTrans;

    private UIManager()
    {
        //实例化canvas对象
        GameObject canvas = GameObject.Instantiate(Resources.Load<GameObject>("UI/Canvas"));
        canvasTrans = canvas.transform;
        //过场景时不删除canvas，保证canvas的唯一性
        GameObject.DontDestroyOnLoad(canvas);
    }

    /// <summary>
    /// 显示面板
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T ShowPanel<T>() where T : BasePanel
    {
        //面板类型(T)与面板名字设置成一样的，这是自己定的规则，方便操作
        //可以直接通过获取T的类型得到面板的名字
        string panelName = typeof(T).Name;
        //如果字典里有面板，则返回面板信息
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }

        //如果没有，则动态创建面板，并存入字典
        //实例化要显示的面板
        GameObject panelObj = GameObject.Instantiate(Resources.Load<GameObject>("UI/" + panelName));
        panelObj.transform.SetParent(canvasTrans, false); //设置面板的父对象

        //得到面板上挂载的脚本，带有脚本的面板(有面板要实现的逻辑和功能)才有面板信息
        T panel = panelObj.gameObject.GetComponent<T>();
        panelDic.Add(panelName, panel);
        //显示自己
        panel.ShowMe();

        return panel;
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    /// <typeparam name="T">面板类名</typeparam>
    /// <param name="isFade">是否淡出之后再删除面板</param>
    public void HidePanel<T>(bool isFade = true) where T:BasePanel
    {
        string panelName = typeof(T).Name;
        //当前面板是否在字典里
        if (panelDic.ContainsKey(panelName))
        {
            if (isFade)
            {
                panelDic[panelName].HideMe(() =>
                {
                    //淡出成功后删除面板
                    GameObject.Destroy(panelDic[panelName].gameObject);
                    panelDic.Remove(panelName); //从字典里移除
                });
            }
            else
            {
                //直接删除
                GameObject.Destroy(panelDic[panelName].gameObject);
                panelDic.Remove(panelName);
            }
        }
        
    }

    //获取面板
    public T GetPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            return panelDic[panelName] as T;
        }
        return null;
    }
}
