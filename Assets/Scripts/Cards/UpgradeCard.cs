using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.Cards
{
    [System.Serializable]
    public class UpgradeCard
    {
        public string cardName;
        public Sprite sprite;
        public string description;
        public int level;
        public AbilityType abilityType; 
        public int[] nextLevels; // какие уровни доступны после этого
        public bool isUnlocked; // карта изучена?
    }
    public enum AbilityType
    {
        YinYangBall,
        ReimuSigil,
        Barrier,
    }
}
