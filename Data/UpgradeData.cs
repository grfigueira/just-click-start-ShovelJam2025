using UnityEngine;

namespace Data
{
    [CreateAssetMenu(fileName = "UpgradeData", menuName = "Game/Upgrade Data", order = 1)]
    public class UpgradeData : ScriptableObject
    {
        public string upgradeName;
        public GameObject upgradePrefab; // implements IUpgrade
    }
}