using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateCounters : BaseCounter
{
    public event EventHandler OnPlateSpawn;
    public event EventHandler OnPlateRemoved;

    [SerializeField]
    private KitchenObjectSO kitchenObjectSO;
    private float SpawnTimer;
    private float SpawnMaxTime=4f;
    private int platesSpawnedAmount;
    private int maxPlatesSpawned = 4;
    private void Update()
    {
        SpawnTimer += Time.deltaTime;
        if (SpawnTimer > SpawnMaxTime)
        {
            SpawnTimer = 0;
            if (KitchenGameManager.instance.IsGamePlaying() && platesSpawnedAmount < maxPlatesSpawned)
            {
                platesSpawnedAmount++;
                OnPlateSpawn?.Invoke(this, EventArgs.Empty);
            }
        }
    }
    public override void Interact(Player player)
    {
        if(!player.HasKitchenObjects())
        {
            if(platesSpawnedAmount > 0)
            {
                platesSpawnedAmount--;
                KitchenObjects.SpwanKitchenObject(player, kitchenObjectSO);
                OnPlateRemoved?.Invoke(this, EventArgs.Empty);
            }
        }
    }

}
