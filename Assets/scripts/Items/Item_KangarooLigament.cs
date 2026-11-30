using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu]
public class Item_KangarooLigament : ItemParent
{
    const float baseline = 2.5f, multiplier = 0.5f;

    // Start is called before the first frame update
    public override void AddEvent()
    {
        ItemManager.AddedToInventory += ItemEventHandler;
    }

    public override void ItemFunctionality()
    {
        //Increase the horizontal velocity gained when jumping;

        float addedXVelocity = quantity > 1 ? baseline+quantity*multiplier : baseline;
        //added add a function that can be called from this instance to increase a variable within player;
    }
}
