using UnityEngine;
using UnityEngine.UI;

namespace Audio
{
    
    public class AudioSettings : MonoBehaviour {
      
        public AudioSource masterAudioSource;
        public Slider masterAudioSlider;
        
        public AudioSource bgmAudioSource;
        public Slider bgmAudioSlider;
        
        public AudioSource sfxAudioSource;
        public Slider sfxAudioSlider;
        
      
      
        public void Start()
        {
            LoadSavedAudioSettings();
            ListenersForAudioSliders();
        }
    
        private void LoadSavedAudioSettings()
        {
            masterAudioSource.volume = PlayerPrefs.GetFloat("masterAudioSource",0.5f);
            masterAudioSlider.value = masterAudioSource.volume;
            
            bgmAudioSource.volume = PlayerPrefs.GetFloat("bgmAudioSource",0.5f);
            bgmAudioSlider.value = bgmAudioSource.volume;
            
            sfxAudioSource.volume = PlayerPrefs.GetFloat("sfxAudioSource",0.5f);
            sfxAudioSlider.value = sfxAudioSource.volume;
        }
    
        private void ListenersForAudioSliders()
        {
            masterAudioSlider.onValueChanged.AddListener(delegate(float arg0)
            {
                AdjustVolume(arg0, masterAudioSource,"masterAudioSource");
            });
            
            bgmAudioSlider.onValueChanged.AddListener(delegate(float arg0)
            {
                AdjustVolume(arg0, bgmAudioSource,"bgmAudioSource");
            });
            
            sfxAudioSlider.onValueChanged.AddListener(delegate(float arg0)
            {
                AdjustVolume(arg0, sfxAudioSource,"sfxAudioSource");
            });
        }
    
    
        private static void AdjustVolume(float volume, AudioSource source, string key)
        {
            PlayerPrefs.SetFloat(key, volume);
            source.volume = volume;
        }
      
    }
}