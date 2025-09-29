using UnityEngine;

public class TestingChest : HealthComponent
{
    [SerializeField] int coinsToDrop;

    [HideInInspector] public DungeonManager dungeonManager;
    // ESTO YA NO EXISTE!!!
    //[HideInInspector] public RoomConnector parentRoom;
    protected override void Die()
    {
        LootChest();
        Destroy(gameObject);
    }

    public void LootChest()
    {
        Bootstrap.addMoney(Random.Range(1, 4));
    }

    //TODO: Esta linea genera problemas, otorgada por el merge
    //public override void GetDamage(float damage)
    //{
    //    if(!dungeonManager.CheckAllRoomEnemies())base.GetDamage(damage);
    //}
}
