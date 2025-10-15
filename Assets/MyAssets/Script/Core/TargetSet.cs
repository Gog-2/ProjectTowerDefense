using System;
using UnityEngine;
using System.Collections.Generic;

public class TargetSet : MonoBehaviour
{
    [SerializeField] private List<Transform> _listKnight = new List<Transform>();
    [SerializeField] private List<Transform> _listEnemy = new List<Transform>();
    [SerializeField] private Transform _baseTransform;
    public void RegisterKnight(Transform knight) => _listKnight.Add(knight);
    public void UnregisterKnight(Transform knight) => _listKnight.Remove(knight);
    public void RegisterEnemy(Transform enemy) => _listEnemy.Add(enemy);
    public void UnregisterEnemy(Transform enemy) => _listEnemy.Remove(enemy);
    
    public Transform GetCloseEnemyToKnight(Transform Knight)
    {
        if (_listEnemy.Count == 0) return null; 

        Transform min = _listEnemy[0];
        float minDistance = Vector3.Distance(Knight.position, min.position);
        for (int i = 1; i < _listEnemy.Count; i++)
        {
            Transform currentEnemy = _listEnemy[i];
            float distance = Vector3.Distance(Knight.position, currentEnemy.position);
        
            if (distance < minDistance)
            {
                minDistance = distance;
                min = currentEnemy;
            }
        }
        return min;
    }

    public Transform GetCloseKnightToEnemy(Transform Enemy)
    {
        if (_listKnight.Count == 0) return _baseTransform; 
        Transform min = _listKnight[0];
        float minDistance = Vector3.Distance(Enemy.position, min.position);
        for (int i = 1; i < _listKnight.Count; i++)
        {
            Transform currentKnight = _listKnight[i];
            float distance = Vector3.Distance(Enemy.position, currentKnight.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                min = currentKnight;
            }
        }
        return min;
    }
}
