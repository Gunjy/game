using System;

namespace StateController
{
    [Serializable]
    public class SecondLevel : ILevel
    {
        public int ID { get; set; }
        public PlayerEntity Player { get; set; }
        public EnemyEntity[] Enemies { get; set; }
        public ElementEntity[] Elements { get; set; }

        public SecondLevel()
        {
            ID = 1;

            Player = new PlayerEntity
            {
                presence = false
            };

            Enemies = new EnemyEntity[]
            {
                new EnemyEntity
                {
                    id = 0,
                    posX = 2.3f,
                    posZ = -1.2f,
                    rotY = -30.0f,
                    isFrozen = false,
                    remainFrozen = 0.0f
                }
            };

            Elements = new ElementEntity[]
            {
                new ElementEntity
                {
                    id = 0,
                    type = ElementType.stones,
                    amount = 5,
                    posX = -2.5f,
                    posZ = -1.2f
                }
            };
        }
    }
}