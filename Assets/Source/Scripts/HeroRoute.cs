using System.Collections.Generic;
using UnityEngine;

public class HeroRoute : MonoBehaviour
{
    [SerializeField] private Transform[] _points;

    public IReadOnlyList<Transform> Points => _points;
    public int PointCount => _points == null ? 0 : _points.Length;

    public bool HasPoints()
    {
        return _points != null && _points.Length > 0;
    }
}
