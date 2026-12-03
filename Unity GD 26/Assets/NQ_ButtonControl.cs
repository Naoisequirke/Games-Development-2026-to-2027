
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NQ_ButtonControl : MonoBehaviour
{

    UnityEngine.UI.Button button;

    TMP_Text text;

    Canvas casvas;

    public RectTransform buttonrec;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        casvas = FindAnyObjectByType<Canvas>();
        if (casvas != null)
        {
            transform.parent = casvas.transform;
        }
       button = GetComponent<UnityEngine.UI.Button>();
        if (button != null) { print("found"); }

        text = GetComponentInChildren<TMP_Text>();
        if (text != null) { print("found"); }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T)){
            text.text = "stuff";
        } 
        if (Input.GetKeyDown(KeyCode.Q))
        {
            button.transform.localScale = new UnityEngine.Vector3(2, 2);
        }

        if (Input.GetKeyDown(KeyCode.R)) 
        {
            buttonrec.anchoredPosition = new UnityEngine.Vector2(150f, 0f);
        }

    }


    internal void  SetPosition(Vector2 position)
    {
        buttonrec.anchoredPosition = position;

    }

    internal void setColor(Color color)
    {
        var colors = GetComponent<Button>().colors;
        colors.normalColor = color;
        GetComponent<Button>().colors = colors;
    }

    internal void setAction(Action doYourThing)
    {
        if (button ==  null)
            button = GetComponent<UnityEngine.UI.Button>();

        button.onClick.AddListener(() => doYourThing());
    }
}
