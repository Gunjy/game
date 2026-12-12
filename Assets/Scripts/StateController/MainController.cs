
namespace StateController
{
    public static class MainController
    {
        public static ILevel[] Levels { get; private set; }
        public static IOController SaveLoad { get; private set; }
        public static bool NextLevel { get; set; }

        public static void Init() { }
        public static void NewGame()
        {
            Levels = new ILevel[]
            {
                new FirstLevel(),
                new SecondLevel()
            };
        }
        public static bool LoadGame(ILevel[] loadedLevels)
        {
            Levels = loadedLevels;
            return true;
        }
        static MainController()
        {
            NewGame();
            SaveLoad = new IOController();
            NextLevel = false;
        }
    }
}
