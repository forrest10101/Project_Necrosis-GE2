using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class WeaponUnlock : MonoBehaviour
{
    public int Weapon = 0;
    public WeaponSystem weaponSystem;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            weaponSystem.WeaponUnlock(Weapon);
            Destroy(gameObject);
        }
    }
}
