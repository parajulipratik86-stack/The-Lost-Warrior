using UnityEngine;

public class StatsSystem : MonoBehaviour
{
    public static StatsSystem Instance;

    [Header("Combat Stats")]
    public float knockbackforce = 5f;
    public float knockbacktime = .3f;
    public float stuntime = .3f;
    public float attckrange = 1f;
    public int damage = 1;

    [Header("Movement")]
    public float speed = 5f;

    [Header("Health stats")]
    public int currenthealth;
    public int maxhealth;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
}
