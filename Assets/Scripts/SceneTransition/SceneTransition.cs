using UnityEngine;
using UnityEngine.SceneManagement;

namespace SceneTransition
{
    public class SceneTransition : MonoBehaviour
    {
        private void Awake()
        {
            var transitionInstances = FindObjectsOfType<SceneTransition>();
            foreach (var transitionInstance in transitionInstances)
            {
                if (transitionInstance != this)
                {
                    Destroy(transitionInstance.gameObject);
                }
            }
            DontDestroyOnLoad(gameObject);
        }
    }
}
