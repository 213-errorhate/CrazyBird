using System.Collections.Generic;
using UnityEngine;

namespace CrazyBird 
{
    public class LevelManager : MonoSingleton<LevelManager>
    {
        public List<Level> levels;
        public Level level;


        public void LoadLevel(int levelID) 
        {
            level = Instantiate(levels[levelID- 1]);
        }
    }
}