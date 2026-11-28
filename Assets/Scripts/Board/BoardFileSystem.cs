using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Board
{
    public static class BoardFileSystem
    {
        private const string BoardStatesFolderName = "BoardStates";
        private const string FileExtention = "txt";
        private static readonly string BoardStatesFolderPath 
            = $"{Application.dataPath}/Resources/{BoardStatesFolderName}";

        public static void Save(string fileName, ProtoBoardState protoBoardState)
        {
            var path = $"{BoardStatesFolderPath}/{fileName}.{FileExtention}";
            using (var fileStream = File.Open(path, FileMode.Create))
                new BinaryFormatter().Serialize(fileStream, protoBoardState);
        }

        public static ProtoBoardState Load(string fileName)
        {
            var path = $"{BoardStatesFolderName}/{fileName}";
            using (var fileStream = new MemoryStream(Resources.Load<TextAsset>(path).bytes))
                return (ProtoBoardState) new BinaryFormatter().Deserialize(fileStream);
        }
    }
}
