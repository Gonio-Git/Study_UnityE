using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject popupPrefab;
    public Transform canvasTransform;
    public string TitleText;
    public string ContentText;

    public void OpenNoticePopup()
    {
        GameObject newPopup = Instantiate(popupPrefab, canvasTransform); //instantiate는 복제본을 생성하기도 하지만 변수에 할당하는 역할도 한다.
        Popup popupScript = newPopup.GetComponent<Popup>();

        popupScript.SetContent(this.TitleText, this.ContentText);
    }
}
