using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerObj : TankBaseObj
{
    public WeaponObj nowWeapon;

    public Transform weaponPos;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // WS 前进后退
        float move = Input.GetAxis("Vertical") * moveSpeed * Time.fixedDeltaTime;
        Vector3 moveVector = transform.forward * move;
        rb.MovePosition(rb.position + moveVector);

        // AD 左右转
        float rotate = Input.GetAxis("Horizontal") * bodyRotationSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, rotate, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    //玩家坦克行为控制
    void Update()
    {
        ////WS 坦克前进
        //this.transform.Translate(Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime * Vector3.forward);

        ////AD 坦克旋转
        //this.transform.Rotate(Input.GetAxis("Horizontal") * bodyRotationSpeed * Time.deltaTime * Vector3.up);

        //鼠标移动 炮台旋转
        tankHead.transform.Rotate(Input.GetAxis("Mouse X") * headRotationSpeed * Time.deltaTime * Vector3.up);

        //鼠标左键点击 开火
        if (Input.GetMouseButtonDown(0))
        {
            Fire();
        }
    }

    /// <summary>
    /// 重写 开火API
    /// </summary>
    public override void Fire()
    {
        if (nowWeapon != null)
        {
            nowWeapon.Fire();
        }
    }

    /// <summary>
    /// 重写 死亡API
    /// </summary>
    public override void Dead()
    {
        Time.timeScale = 0;
        LosePanel.Instance.ShowMe();
    }

    /// <summary>
    /// 重写 受伤API
    /// </summary>
    /// <param name="other"></param>
    public override void Wound(TankBaseObj other)
    {
        base.Wound(other);
        //更新 玩家左下角血条
        GamePanel.Instance.UpdateHP(this.maxHP, this.nowHP);
    }

    public void ChangeWeapon(GameObject obj)
    {
        if (nowWeapon != null)
        {
            Destroy(nowWeapon.gameObject);
            nowWeapon = null;
        }

        GameObject weaponObj = Instantiate(obj, weaponPos, false);
        nowWeapon = weaponObj.GetComponent<WeaponObj>();
        nowWeapon.SetFather(this);
    }
}
