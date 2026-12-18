using System.Collections;
using UnityEngine;

public class USEITEM : MonoBehaviour
{
    public void ApplyItemEffects(ItemSo itemSO)
    {
        if (itemSO.currenthealth > 0)
        {
            StatsSystem.Instance.UpdateHealth(itemSO.currenthealth);
        }
        if (itemSO.maxhealth > 0)
        {
            StatsSystem.Instance.UpdateMaxHealth(itemSO.maxhealth);
        }
        if (itemSO.speed > 0)
        {
            StatsSystem.Instance.UpdateSpeed(itemSO.speed);
        }
        if (itemSO.duration > 0)
        {
            StartCoroutine(EffectTimer(itemSO, itemSO.duration));
        }
    }

    private IEnumerator EffectTimer(ItemSo itemSO,float duration)
    {
        yield return new WaitForSeconds(duration);
        if (itemSO.currenthealth > 0)
        {
            StatsSystem.Instance.UpdateHealth(-itemSO.currenthealth);
        }
        if (itemSO.maxhealth > 0)
        {
            StatsSystem.Instance.UpdateMaxHealth(-itemSO.maxhealth);
        }
        if (itemSO.speed > 0)
        {
            StatsSystem.Instance.UpdateSpeed(-itemSO.speed);
        }
    }
}
