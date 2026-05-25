using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : MonoBehaviour
{
    // Update is called once per frame
    void Update()
    {
        LoadScene loadScene = GetComponent<LoadScene>();
        if (Input.GetKeyDown(KeyCode.Space)) loadScene.Load("GameScene");
    }
}
