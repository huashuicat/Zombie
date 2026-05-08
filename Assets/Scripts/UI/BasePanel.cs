using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class BasePanel : MonoBehaviour
{
    private CanvasGroup cg; //控制面板透明度的组件
    private float alphaSpeed = 10;  // 淡入淡出的速度
    private bool isShow = false;   //是否显示面板

    //隐藏完毕后想要做的事情(类似于先创建一个箱子，用来装方法的)
    private UnityAction hideCallBack = null;

    protected virtual void Awake()
    {
        //获取canvasgroup组件，如果没有则添加
        cg = GetComponent<CanvasGroup>();
        if (cg == null)
        {
            cg = this.gameObject.AddComponent<CanvasGroup>();
        }
    }

    // Start is called before the first frame update
    protected virtual void Start()
    {
        
        Init();
    }

    /// <summary>
    /// 注册控件事件的方法，所有的子面板都需要去注册一些控件事件
    /// 所以写成抽象方法，让子类必须去实现
    /// </summary>
    public abstract void Init();

    public virtual void ShowMe()
    {
        cg.alpha = 0;
        isShow = true;
    }

    public virtual void HideMe(UnityAction callback)
    {
        cg.alpha = 1;
        isShow = false;
        hideCallBack = callback; //(把传入的方法装进箱子)
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if(isShow == true && cg.alpha != 1)
        {
            //透明度从0一点一点增加
            cg.alpha += alphaSpeed * Time.deltaTime;
            if (cg.alpha >= 1)
            {
                cg.alpha = 1;
            }
        }
        else if(!isShow && cg.alpha != 0)
        {
            //透明度从1一点一点减少
            cg.alpha -= alphaSpeed * Time.deltaTime;
            if (cg.alpha <= 0)
            {
                cg.alpha = 0;
                // 面板淡出成功后执行的某些逻辑(执行箱子里的方法)
                hideCallBack?.Invoke();
            }
        }
    }

}
