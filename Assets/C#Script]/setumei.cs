using UnityEngine;

public class setumei : MonoBehaviour
{
    public GameObject panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Set()
    {
            panel.SetActive(true);
    }

    public void Setf()
    {
            panel.SetActive(false);
    }
}
