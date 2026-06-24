using UnityEngine;

public class DamageDummyKim : MonoBehaviour, IDamageable
{
    [SerializeField] private int hp = 100;

    public void TakeDamage(int damage)
    {
        hp -= damage;

        Debug.Log($"{gameObject.name} HP : {hp}");

        if (hp <= 0)
        {
            Debug.Log($"{gameObject.name} »ç¸Á");

        }
    }
}