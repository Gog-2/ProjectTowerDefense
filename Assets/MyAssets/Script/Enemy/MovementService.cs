using UnityEngine;

public class MovementService
{
   private readonly TargetSet _targetSet;
   private Transform _targetTransform;
   private Transform _unitsTransform;
   private float _speed;
   public MovementService(TargetSet targetSet) 
   {
       _targetSet = targetSet;
   }
   
   public void TakeStats(Transform units, float speed)
   {
       _unitsTransform = units;
       _speed = speed;
   }
   public Transform SetTarget(int type)
   {
       if (_unitsTransform == null) return _unitsTransform; 
       switch (type)
       {
           case 2:
               _targetTransform = _targetSet.GetCloseEnemyToKnight(_unitsTransform);
               return _targetTransform;
           case 3:
               _targetTransform = _targetSet.GetCloseKnightToEnemy(_unitsTransform);
               return _targetTransform;
           default:
               return _unitsTransform;
       }
   }
   
   public void Move(Transform _target)
   {
       if (_target == null || _unitsTransform == null)
       {
           return; 
       }
       Vector3 direction = (_target.position - _unitsTransform.position).normalized;
       _unitsTransform.position += direction * _speed * Time.deltaTime;
   }
}
