
namespace StateController
{
    public interface ILevel
    {
        int ID { get; set; }
        PlayerEntity Player { get; set; }
        EnemyEntity[] Enemies { get; set; }
        ElementEntity[] Elements { get; set; }
    }

    public struct PlayerEntity
    {
        public bool presence;
        public int health;
        public int stones;
        public int takeoffs;
        public float posX;
        public float posZ;
        public float rotY;
        public bool isFly;
        public float remainFly;
    }
    public struct EnemyEntity
    {
        public int id;
        public float posX;
        public float posZ;
        public float rotY;
        public bool isFrozen;
        public float remainFrozen;
    }
    public struct ElementEntity
    {
        public int id;
        public ElementType type;
        public int amount;
        public float posX;
        public float posZ;
    }
    public enum ElementType
    {
        stones,
        takeoff
    }
}
