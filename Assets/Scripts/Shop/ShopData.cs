using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ShopData
{
    public float weaponPrice;
    public float statusPrice;

    public ShopData(Shop_Manager shop)
    {
        weaponPrice = shop.weaponPrice;
        statusPrice = shop.statusPrice;
    }
}
