using UnityEngine;
using System.Collections.Generic;

public class Three_Center : MonoBehaviour, IGeometryScope
{

    public GeometryMask geometryMask {get; private set;}

    private void Awake()
    {
        geometryMask = new GeometryMask();
        geometryMask.Mask = new List<Vector2Int>();
        geometryMask.Mask.Add(new Vector2Int(0,0));
        geometryMask.Mask.Add(new Vector2Int(1,0));
        geometryMask.Mask.Add(new Vector2Int(2,0));
    }

}

