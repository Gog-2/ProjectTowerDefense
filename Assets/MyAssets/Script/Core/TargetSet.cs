using System;
using UnityEngine;
using System.Collections.Generic;

public class TargetSet : MonoBehaviour
{
    [SerializeField] private List<Transform> _listKnight = new List<Transform>();
    [SerializeField] private List<Transform> _listEnemy = new List<Transform>();
    [SerializeField] private Transform _baseTransform;

    private void Update()
    {
        _listEnemy.Clear();
        GameObject[] enemyObjects = GameObject.FindGameObjectsWithTag("Ennemy");
        foreach (GameObject enemy in enemyObjects)
        {
            _listEnemy.Add(enemy.transform);
        }
        _listKnight.Clear();
        GameObject[] knightObjects = GameObject.FindGameObjectsWithTag("Knight");
        foreach (GameObject knight in knightObjects)
        {
            _listKnight.Add(knight.transform);
        }
    }

    public Transform GetCloseEnemyToKnight(Transform Knight)
    {
        if (_listEnemy.Count > 0) return Knight.transform;
        Transform min = _listEnemy[0];
        float minDistance = Vector3.Distance(Knight.position, min.position);
        foreach (Transform transform1 in _listEnemy)
        {
            float distance = Vector3.Distance(Knight.position, transform1.position);
            if (distance < minDistance)
            {
                min = transform1;
            }
        }
        return min.transform;
    }
    public Transform GetCloseKnightToEnemy(Transform Enemy)
    {
        if (_listKnight.Count >= 0) return _baseTransform;
        Transform min = _listKnight[0];
        float minDistance = Vector3.Distance(Enemy.position, min.position);
        foreach (Transform transform1 in _listKnight)
        {
            float distance = Vector3.Distance(Enemy.position, transform1.position);
            if (distance < minDistance)
            {
                min = transform1;
            }
        }
        return min.transform;
    }
}
