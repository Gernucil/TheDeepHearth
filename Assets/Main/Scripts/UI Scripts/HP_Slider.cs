using UnityEngine;
using UnityEngine.UI;

public class HP_Slider : MonoBehaviour
{
    [SerializeField] private Slider _slider;
    public void LookAtYourHP(int _playerHP)
    {
        _slider.value = _playerHP; 
    }
}
