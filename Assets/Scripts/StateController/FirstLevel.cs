using System;

namespace StateController
{
    [Serializable]
    public class FirstLevel : ILevel
    {
        public int ID { get; set; }
        public PlayerEntity Player { get; set; }
        public EnemyEntity[] Enemies { get; set; }
        public ElementEntity[] Elements { get; set; }

        public FirstLevel()
        {
            ID = 0;

            Player = new PlayerEntity
            {
                presence = true,
                health = 10,
                stones = 0,
                takeoffs = 1,
                posX = 0.0f,
                posZ = 7.0f,
                rotY = 180.0f,
                isFly = false,
                remainFly = 0.0f
            };

            Enemies = new EnemyEntity[]
            {
                new EnemyEntity
                {
                    id = 0,
                    posX = 3.0f,
                    posZ = 4.0f,
                    rotY = -45.0f,
                    isFrozen = false,
                    remainFrozen = 0.0f
                },
                new EnemyEntity
                {
                    id = 1,
                    posX = -2.0f,
                    posZ = -6.0f,
                    rotY = 0.0f,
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
                    amount = 3,
                    posX = -4.0f,
                    posZ = 4.0f
                },
                new ElementEntity
                {
                    id = 1,
                    type = ElementType.takeoff,
                    amount = 1,
                    posX = 4.5f,
                    posZ = -6.0f
                }
            };
        }
    }
}
