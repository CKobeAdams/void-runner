using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu]
public class Item_ClamFeather : ItemParent
{
    const int baseline = 1, multiplier = 1;

    public override void AddEvent()
    {
        ItemManager.AddedToInventory += ItemEventHandler;
    }

    public override void ItemFunctionality()
    {
        int maxJumps = quantity > 1 ? baseline + quantity * multiplier : baseline;

        //call a function in the item manager that adds jumps
    }

    
}
