
using UnityEngine;

public class WrongButtonClick : MonoBehaviour
{
    public GameObject UI;

    
   public void Wrong()
    {
        UI.SetActive(true);
    }
}
