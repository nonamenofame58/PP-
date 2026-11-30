using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class GUIScript : MonoBehaviour
{


    private UIDocument _document;

    private Button _button;
    private Button _buttonTwo;
    private Button _buttonThree;
    private Button _buttonFour;

    public AudioSource _audioSource;
    public AudioSource _audioSourceTwo;
    public AudioSource _audioSourceThree;
    public AudioSource _audioSourceFour;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _document = GetComponent<UIDocument>();

        _button = _document.rootVisualElement.Q("ButtonOne") as Button;
        _buttonTwo = _document.rootVisualElement.Q("ButtonTwo") as Button;
        _buttonThree = _document.rootVisualElement.Q("ButtonThree") as Button;
        _buttonFour = _document.rootVisualElement.Q("ButtonFour") as Button;
        _button.RegisterCallback<ClickEvent>(OnPlayGameClick);
        _buttonTwo.RegisterCallback<ClickEvent>(OnPlayGameClickTwo);
        _buttonThree.RegisterCallback<ClickEvent>(OnPlayGameClickThree);
        _buttonFour.RegisterCallback<ClickEvent>(OnPlayGameClickFour);


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPlayGameClick(ClickEvent evt)
    {
        Debug.Log("You Pressed");
        
        _audioSource.Play();
    }

    public void OnPlayGameClickTwo(ClickEvent evt)
    {
        Debug.Log("You Pressed");

        _audioSourceTwo.Play();
    }

    public void OnPlayGameClickThree(ClickEvent evt)
    {
        Debug.Log("You Pressed");

        _audioSourceThree.Play();
    }

    public void OnPlayGameClickFour(ClickEvent evt)
    {
        Debug.Log("You Pressed");

        _audioSourceFour.Play();
    }



}
