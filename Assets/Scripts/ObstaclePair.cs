using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstaclePair : MonoBehaviour
{
    public ObstacleDrawing s1;
    public ObstacleDrawing s2;
    [SerializeField] GameObject mask;

    // Start is called before the first frame update
    void Start()
    {
        GameObject newMask = Instantiate(mask);
        MaskCreation mscr = newMask.GetComponent<MaskCreation>();
        mscr.s1 = s1;
        mscr.s2 = s2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
