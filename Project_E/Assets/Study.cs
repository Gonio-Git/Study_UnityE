using UnityEngine;

public class Study : MonoBehaviour
{
    public string say = "";
    public char text = 'a';
    public int var01 = 1;
    public float var02 = 0.4f;
    public double var03 = 0.5;
    public bool var04 = true;

    [SerializeField]
    string aaaa = "";
    void Start()
    {
        Debug.Log(this.say);
    }

    void Update()
    {
        
    }
}
