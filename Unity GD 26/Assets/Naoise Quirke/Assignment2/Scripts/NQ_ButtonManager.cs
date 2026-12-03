using UnityEngine;

public class NQ_ButtonManager : MonoBehaviour
{

    public GameObject buttonclonetemplate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            GameObject newButtonGO = Instantiate(buttonclonetemplate);
            NQ_ButtonControl newButton = newButtonGO.GetComponent<NQ_ButtonControl>();
            newButton.SetPosition(new Vector2(Random.Range(0, 500),Random.Range(0,500)));
            newButton.setColor(Color.blue);
            newButton.setAction(DoYourThing);
        }

    }
    void DoYourThing() {
        print("Did my thing");
    }
}
