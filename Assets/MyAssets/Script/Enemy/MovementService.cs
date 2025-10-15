using UnityEngine;

public class MovementService
{
   public TargetSet TargetSet;
   private Transform _target;
   private Transform _units;
   private float _speed;

   public void TakeStats(Transform units, float speed)
   {
    _units = units;
    _speed = speed;
   }

   public void SetTarget(Transform target)
   {
       _target = target;
   }

   public void Move()
   {
       Vector3 direction = (_target.position - _units.position).normalized;
       _units.position += direction * _speed * Time.deltaTime;
   }
}
