using System.IO;
using System.Xml.Serialization;
using UnityEngine;

namespace StateController
{
    public class IOController
    {
        public bool[] ItemID { get; private set; }
        public string[] ItemIDDate { get; private set; }

        private readonly string _rootPath;

        public bool SaveGame(int ID)
        {
            bool[] updateItemID = new bool[3];
            string[] updateItemIDDate = new string[3];
            for (int i=0; i < 3; i++)
            {
                updateItemID[i] = ItemID[i];
                updateItemIDDate[i] = ItemIDDate[i];
            }

            DirectoryInfo[] ItemFolders = new DirectoryInfo(_rootPath).GetDirectories("ItemID?");
            foreach (DirectoryInfo i in ItemFolders)
            {
                int.TryParse(i.Name.Substring(i.Name.Length - 1), out int folderID);
                if (folderID == ID) { i.Delete(true); }
            }
            DirectoryInfo currentItemFolder = 
                new DirectoryInfo(_rootPath).CreateSubdirectory("ItemID" + ID.ToString());
            for (int i=0; i < MainController.Levels.Length; i++)
            {
                string currentLevelFile = currentItemFolder.FullName + Path.DirectorySeparatorChar + 
                    "LevelID" + i.ToString() + ".xml";
                XmlSerializer levelToXML = new XmlSerializer(MainController.Levels[i].GetType());
                using (FileStream levelToXMLFile = 
                    new FileStream(currentLevelFile, FileMode.Create, FileAccess.Write))
                {
                    levelToXML.Serialize(levelToXMLFile, MainController.Levels[i]);
                }
            }
            updateItemID[ID] = true;
            updateItemIDDate[ID] = currentItemFolder.CreationTime.ToString();
            ItemID = updateItemID;
            ItemIDDate = updateItemIDDate;

            return true;
        }
        public void LoadGame(int ID)
        {
            if (ItemID[ID] == true)
            {
                ILevel[] loadedLevels = new ILevel[MainController.Levels.Length];
                string currentItemFolder = _rootPath + Path.DirectorySeparatorChar + "ItemID" + ID.ToString();
                for (int i = 0; i < MainController.Levels.Length; i++)
                {
                    XmlSerializer XMLToLevel = new XmlSerializer(MainController.Levels[i].GetType());
                    using (FileStream XMLToLevelFile = File.OpenRead(currentItemFolder + 
                        Path.DirectorySeparatorChar + "LevelID" + i.ToString() + ".xml"))
                    {
                        loadedLevels[i] = (ILevel)XMLToLevel.Deserialize(XMLToLevelFile);
                    }
                }
                if (MainController.LoadGame(loadedLevels))
                {
                    LevelsController.MenuSelectItem = LevelsController.MenuSelect.loadGame;
                }
            }
        }
        
        public IOController()
        {
            if (!Application.isEditor)
            {
                _rootPath = Application.persistentDataPath;
            }
            else
            {
                _rootPath = "C" + Path.VolumeSeparatorChar + Path.DirectorySeparatorChar + "temp";
            }

            bool[] updateItemID = new bool[3];
            string[] updateItemIDDate = new string[3];

            int numberOfLevels = MainController.Levels.Length;
            DirectoryInfo[] ItemFolders = new DirectoryInfo(_rootPath).GetDirectories("ItemID?");
            foreach (DirectoryInfo i in ItemFolders)
            {
                int.TryParse(i.Name.Substring(i.Name.Length - 1), out int id);
                if (id == 0 || id == 1 || id == 2)
                {
                    int statusOK = 0;
                    FileInfo[] levelFiles = i.GetFiles("LevelID?.xml");
                    if (levelFiles.Length >= numberOfLevels)
                    {
                        for (int j = 0; j < numberOfLevels; j++)
                        {
                            foreach (FileInfo k in levelFiles)
                            {
                                if (k.Name == ("LevelID" + j.ToString() + ".xml"))
                                {
                                    statusOK++;
                                    break;
                                }
                            }
                        }
                    }
                    if (statusOK == numberOfLevels)
                    {
                        updateItemID[id] = true;
                        updateItemIDDate[id] = i.CreationTime.ToString();
                    }
                }
            }

            ItemID = updateItemID;
            ItemIDDate = updateItemIDDate;
        }
    }
}
