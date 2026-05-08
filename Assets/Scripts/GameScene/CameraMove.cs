using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public Transform target; //相机要看向的目标
    public Vector3 offSet;  //相机相对与目标的偏移量
    public float bodyHeight; //相机看向目标身上具体点相对目标脚下向上的偏移量

    public float moveSpeed; //相机的移动速度
    public float rotationSpeed; //相机的旋转速度

    private Vector3 cameraTargetPos; //相机要移动到的目标位置
    private Quaternion cameraRotationPos;  //相机看向目标位置的四元数

    // Update is called once per frame
    void Update()
    {
        if (target == null)
            return;
        // 相机目标位置相对于看向目标 向后偏移
        cameraTargetPos = target.position + target.forward * offSet.z;
        // 向上偏移
        cameraTargetPos += target.up * offSet.y;
        // 左右偏移
        cameraTargetPos += target.right * offSet.x;
        //通过插值运输让相机不断向移动的目标位置移动
        this.transform.position = Vector3.Lerp(this.transform.position, cameraTargetPos, moveSpeed * Time.deltaTime);

        //得到相机看向目标位置的四元数 LookRotationn括号内是得到相机移动目标位置到
        //相机看向目标位置的向量
        cameraRotationPos = Quaternion.LookRotation(target.position + target.up * bodyHeight - cameraTargetPos);
        //让相机不断旋转看向目标
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, cameraRotationPos, rotationSpeed*Time.deltaTime);

    }

    /// <summary>
    /// 设置相机看向的目标对象
    /// </summary>
    /// <param name="player"></param>
    public void SetTarget(Transform player)
    {
        target = player;
    }
}
