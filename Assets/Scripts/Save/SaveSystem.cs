using System;
using System.IO;
using IronOdyssey.Data;
using UnityEngine;

namespace IronOdyssey.Save
{
    public class SaveSystem
    {
        private const string SaveFileName = "iron_odyssey_save.json";
        private readonly string _path;

        public SaveSystem()
        {
            _path = Path.Combine(Application.persistentDataPath, SaveFileName);
        }

        public void Save(GameStateData state)
        {
            state.lastUnixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            string json = JsonUtility.ToJson(state, true);
            File.WriteAllText(_path, json);
        }

        public GameStateData LoadOrCreate(GameBalanceSO balance)
        {
            if (!File.Exists(_path))
            {
                return new GameStateData
                {
                    credits = balance.startingCredits,
                    lifetimeCredits = 0,
                    lastUnixTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
                };
            }

            string json = File.ReadAllText(_path);
            var loaded = JsonUtility.FromJson<GameStateData>(json);
            if (loaded == null)
            {
                loaded = new GameStateData { credits = balance.startingCredits };
            }

            return loaded;
        }
    }
}
