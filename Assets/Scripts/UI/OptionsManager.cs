using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionsManager : MonoBehaviour
{

    private GameObject generalMenu;
    private GameObject keyMenu;
    private GameObject idkMenu;
    private void Awake()
    {
        generalMenu = transform.GetChild(0).gameObject;
        keyMenu = transform.GetChild(1).gameObject;
        idkMenu = transform.GetChild(2).gameObject;
    }
    public void toggleGeneralMenu()
    {
        turnOffOthers();
        generalMenu.SetActive(true);
    }
    public void toggleKeyMenu()
    {
        turnOffOthers();
        keyMenu.SetActive(true);
    }
    public void toggleIdkMenu()
    {
        turnOffOthers();
        idkMenu.SetActive(true);
    }
    private void turnOffOthers()//might need to add if statements (to not double close) for extra coolness factor
    {
        generalMenu.SetActive(false);
        idkMenu.SetActive(false);
        keyMenu.SetActive(false);
}
    private void OnEnable()
    {
        if(generalMenu == null)
        {
            generalMenu = transform.GetChild(0).gameObject;
        }
        toggleGeneralMenu();
        Cursor.lockState = CursorLockMode.None;
    }
    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }
}
