using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] float explosionDamage = 100f;
    [SerializeField] Collider2D explosionCollider;

    WaitForSeconds waitExplosionTime = new WaitForSeconds(0.1f);

    void OnEnable()
    {
        StartCoroutine(ExplosionCoroutine());
    }

    void OTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Enemy>(out Enemy enemy))
        {
            // 当检测到任何敌人在触发器范围内，则敌人受到爆炸伤害
            enemy.TakeDamage(explosionDamage);
        }
    }

    IEnumerator ExplosionCoroutine()
    {
        // 当特效生成时启用爆炸检测碰撞体
        explosionCollider.enabled = true;

        yield return waitExplosionTime;

        // 爆炸检测完毕后关闭碰撞体
        explosionCollider.enabled = false;
    }
}
