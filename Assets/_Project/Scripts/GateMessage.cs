using System;
using System.Collections;
using TMPro;
using UnityEngine;

// Tells the player why the gate is locked
public class GateMessage : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private float showTime = 2f;

    private TextMeshProUGUI messageText;

    void Awake()
    {
        messageText = GetComponent<TextMeshProUGUI>();
        messageText.text = "";
    }

    void OnEnable()
    {
        gameManager.GateLocked += ShowMessage;
    }

    void OnDisable()
    {
        gameManager.GateLocked -=  ShowMessage;
    }

    void ShowMessage(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowForAWhile(message));
    }

    IEnumerator ShowForAWhile(string message)
    {
        messageText.text = message;
        yield return new WaitForSeconds(showTime);
        messageText.text = "";
    }
}