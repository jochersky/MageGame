using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class SceneFadeManager : MonoBehaviour
{
    [SerializeField] private Image fadeOutImage;
    [Range(0.1f, 10f), SerializeField] private float defaultFadeOutSpeed = 5f;
    [Range(0.1f, 10f), SerializeField] private float defaultFadeInSpeed = 5f;
    [Range(0.001f, 0.25f), SerializeField] private float musicFadeSpeed = 0.025f;
    private float _currFadeOutSpeed;
    private float _currFadeInSpeed;
    [SerializeField] private Color defaultFadeOutColor;
    public Color _currFadeOutColor;
    
    public bool IsFadingOut { get; private set; }
    public bool IsFadingIn { get; private set; }
    
    public static SceneFadeManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        
        _currFadeOutSpeed = defaultFadeOutSpeed;
        _currFadeInSpeed = defaultFadeInSpeed;

        _currFadeOutColor = defaultFadeOutColor;
        fadeOutImage.color = _currFadeOutColor;
    }

    private void Update()
    {
        if (IsFadingOut)
        {
            if (_currFadeOutColor.a > 0f)
            {
                _currFadeOutColor.a -= Time.deltaTime * _currFadeOutSpeed;
                fadeOutImage.color = _currFadeOutColor;
                
                AudioManager.instance.UpdateMusicManagerVolumeByAmt(musicFadeSpeed);
            }
            else
            {
                IsFadingOut = false;
            }
        }

        if (IsFadingIn)
        {
            if (_currFadeOutColor.a < 1f)
            {
                _currFadeOutColor.a += Time.deltaTime * _currFadeInSpeed;
                fadeOutImage.color = _currFadeOutColor;
                AudioManager.instance.UpdateMusicManagerVolumeByAmt(-musicFadeSpeed);
            }
            else
            {
                IsFadingIn = false;
            }
        }
    }

    public void StartFadingIn(float newFadeOutSpeed, float newFadeInSpeed, Color newFadeOutColor)
    {
        _currFadeOutColor = newFadeOutColor == Color.pink ? defaultFadeOutColor : newFadeOutColor;
        _currFadeInSpeed = newFadeInSpeed == 0f ? defaultFadeInSpeed : newFadeInSpeed;
        _currFadeOutSpeed = newFadeOutSpeed == 0f ? defaultFadeOutSpeed : newFadeOutSpeed;
        _currFadeOutColor.a = 0;
        IsFadingIn = true;
    }

    public void StartFadingOut()
    {
        if (fadeOutImage.color.a < 1f) return;
        
        AudioManager.instance.SetMusicManagerVolume(0f);
        IsFadingOut = true;
    }
}
