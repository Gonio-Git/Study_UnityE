using System.Collections.Generic;
using UnityEngine;

public class Control : MonoBehaviour
{
    public int a;
    public int b;
    public string fruit;
    public int[] arr2 = new int[1];

    public char [,] arr3 = new char[2,2];
    public List<string> lister = new List<string>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
        if(a > b)
        {
            Debug.Log("a 가 b 보다 큽니다.");
        }
        else if (a < b)
        {
            Debug.Log("a 가 b 보다 크지 않습니다.");
        }
        else
        {
            Debug.Log("a 와 b 는 같습니다.");
        }

        switch(this.fruit)
        {
            case "사과":
                Debug.Log("사과는 빨갛습니다.");
                break;
            case "바나나":
                Debug.Log("바나나는 노랗습니다.");
                break;
            case "포도":
                Debug.Log("포도는 보라색입니다.");
                break;
            default:
                Debug.Log("알 수 없는 과일입니다.");
                break;
        }

        for(int i = 0; i < 5; i++)
        {
            Debug.Log("i 의 값" + i);
        }

        while(a <10)
        {
            Debug.Log("a 의 값" + a);
            a++;
        }

        do
        {
            Debug.Log("b 의 값: " + b);
            b--;
        }
        while (b > 0);
        */

        string[] arr = new string[5];
        arr[0] = "강대원";
        arr[1] = "민영희";
        arr[2] = "박두팔";
        arr[3] = "안선생";
        arr[4] = "함수빈";

        for(int i = 0; i < 5; i++)
        {
            //Debug.Log(arr[i]);
        }

        arr = new string[6];

        int[] scores = { 90, 85, 70, 95, 100 };

        for(int j = 0; j < arr2.Length; j++)
        {
            //Debug.Log("배열의 값: " + arr2[j]);
        }
        


        int[,] samsam = { {1,2,3 }, {4,5,6 }, {7,8,9 }, {10,11,12 } };
        //Debug.Log(samsam[3,2]);

        List<string> studentList = new List<string>();
        studentList.Add("강대원");
        studentList.Add("민영희");
        studentList.Add(null);
        studentList.Add("안선생");
        studentList.Add("함수빈");

        studentList.RemoveAt(1);

        for(int k = 0; k < studentList.Count; k++)
        {
            Debug.Log("학생 이름: " + studentList[k]);
        }
    }
}
