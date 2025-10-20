using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CookieClicker : MonoBehaviour
{
    public TextMeshProUGUI cookieCountText;
    public GameObject skipImage;
    public GameObject settingImage;
    public GameObject lightImage;
    public GameObject mouseImage;
    
    private int cookieCount = 0;
    
    
    public void OnCookieClick()
    {
        cookieCount++;
        UpdateCookieCountText();
        if (cookieCount >= 15)
        {
            skipImage.SetActive(true);
            
        }
        
        if (cookieCount >= 30)
        {
            settingImage.SetActive(true);
        }
        
        if (cookieCount >= 45)
        {
            lightImage.SetActive(true);
        }
        
        if (cookieCount >= 60)
        {
            mouseImage.SetActive(true);
        }
    }
    
    private void UpdateCookieCountText()
    {
        cookieCountText.text = cookieCount.ToString();
    }
    
}
