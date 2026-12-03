using UnityEngine;

namespace CoolPlatformer
{
    public class PlayerStatsResetter : MonoBehaviour
    {
        public void ResetPlayerStats()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
    }
}