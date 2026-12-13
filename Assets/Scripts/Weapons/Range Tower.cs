using UnityEngine;

public class RangeTower : Tower
{
    [SerializeField] private GameObject bullet;

    protected override void PerformAttack()
    {
        base.PerformAttack();
        if (target == null) return;

        if (!target.activeInHierarchy)
        {
            target = null;
        }
        else
        {
            base.PerformAttack();
            bullet.transform.position = transform.position;
            bullet.transform.rotation = transform.rotation;

            Vector2 bulletDirection = GetDirection(target.transform.position, bullet.transform.position);

            bullet.transform.up = bulletDirection;

            bullet.SetActive(true);

        }
    }
}
