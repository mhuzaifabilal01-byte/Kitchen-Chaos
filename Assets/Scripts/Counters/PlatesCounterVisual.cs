using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatesCounterVisual : MonoBehaviour
{
    [SerializeField]
    private PlateCounters plateCounters;
    [SerializeField]
    private Transform counterTopPosition;
    [SerializeField]
    private Transform plateVisual;
    private List<GameObject> plateVisualGameObjectList;
    private void Awake()
    {
        plateVisualGameObjectList=new List<GameObject>();
    }
    private void Start()
    {
        plateCounters.OnPlateSpawn += PlateCounter_OnPlateSpawn;
        plateCounters.OnPlateRemoved += PlateCounters_OnPlateRemoved;
    }

    private void PlateCounters_OnPlateRemoved(object sender, System.EventArgs e)
    {
       GameObject plateGameObject = plateVisualGameObjectList[plateVisualGameObjectList.Count-1];
        plateVisualGameObjectList.Remove(plateGameObject);
        Destroy(plateGameObject);
    }

    private void PlateCounter_OnPlateSpawn(object sender, System.EventArgs e)
    {
        Transform plateVisualTransform = Instantiate(plateVisual, counterTopPosition);
        float plateOffSet = 0.1f;
        plateVisualTransform.localPosition = new Vector3(0, plateOffSet * plateVisualGameObjectList.Count, 0);
        plateVisualGameObjectList.Add(plateVisualTransform.gameObject);
    }
}
