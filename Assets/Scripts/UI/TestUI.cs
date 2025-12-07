using UnityEngine;
using UnityEngine.UI;

public class TestUI : MonoBehaviour
{
 [SerializeField] private Toggle toggle;
 [SerializeField] private Dropdown dropdown;
 [SerializeField] private Slider slider;
    void Start()
    {
        dropdown.onValueChanged.AddListener(Dropdown);
        dropdown.options.Add(new Dropdown.OptionData(text:"Ultra"));
        
        slider.onValueChanged.AddListener(Slider);
        
        toggle.onValueChanged.AddListener(Toggle);
    }

    private void Dropdown(int value)
    {
        switch (value)
        {
            case 0:
                Debug.Log("Low Graphics Settings");
                break;
            case 1:
                Debug.Log("Medium Graphics Settings");
                break;
            case 2:
                Debug.Log("High Graphics Settings");
                break;
            case 3:
                Debug.Log("Ultra Graphics Settings");
                break;
        }
    }
    private void Slider(float value)
    {
        Debug.Log(value);
    }
    private void Toggle(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("On"); 
        }
        else
        {
            Debug.Log("Of");
        }
    }

}
