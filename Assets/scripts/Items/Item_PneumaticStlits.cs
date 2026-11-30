using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Item_PneumaticStlits : ItemParent
{
    const float baseline = 0.1f, multiplier = 0.1f;



    public override void AddEvent()
    {
        ItemManager.StatAdjustments += ItemEventHandler;
    }

    public override void ItemFunctionality()
    {
        //Adjust a stat within the item manager
        //the item manager has a function to call from other areas to get the stat
        //They can use the stats from there
    }
}
