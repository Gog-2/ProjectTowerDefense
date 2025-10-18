using UnityEngine;

public class MovementService
{
    private LVLmanager _lvlmanager;
    private Transform _unitsTransform;
    private float _speed;
    private int _currentIndex;
    private bool _reverse;

    public void TakeStats(Transform units, float speed, bool reverse)
    {
        _unitsTransform = units;
        _speed = speed;
        _reverse = reverse;
        _lvlmanager = LVLmanager.main;
        if (_lvlmanager.Path == null || _lvlmanager.Path.Length == 0)
        {
            Debug.LogError("Path is null or empty");
        }
        _currentIndex = _reverse ? _lvlmanager.Path.Length - 1 : 0;
        Debug.Log($"Initial index set to: {_currentIndex}");
    }

    public void Move(Rigidbody2D rb)
    {
        if (_lvlmanager == null || _lvlmanager.Path.Length == 0)
        {
            Debug.LogError("Level manager is null or path is empty");
            return;
        }
        Transform target = _lvlmanager.Path[_currentIndex];
        Vector2 targetPosition = target.position;
        Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPosition, _speed * Time.deltaTime);
        rb.MovePosition(newPosition);
        
        if (Vector2.Distance(rb.position, targetPosition) < 0.1f)
        {
            if (_reverse)
            {
                _currentIndex--;
                if (_currentIndex < 0)
                {

                }
            }
            else
            {
                _currentIndex++;
                if (_currentIndex >= _lvlmanager.Path.Length - 1)
                {

                }
            }
            if (_currentIndex < 0 || _currentIndex >= _lvlmanager.Path.Length)
            {
                Debug.Log("Reached end of path.");
            }
        }
    }
}