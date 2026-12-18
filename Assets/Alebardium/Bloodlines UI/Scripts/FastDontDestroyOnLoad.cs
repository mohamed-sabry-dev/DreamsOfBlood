using UnityEngine;

namespace BloodlinesUI
{
    public class FastDontDestroyOnLoad : MonoBehaviour
    {
        private void Start()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
