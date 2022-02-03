using UnityEngine;

namespace SceneTransition
{
    public class SceneTransition : MonoBehaviour
    {
        // Start is called before the first frame update
        private Animator _animator;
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
