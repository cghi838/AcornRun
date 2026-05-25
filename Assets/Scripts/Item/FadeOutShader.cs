using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Assignment3: Chosen Concept 3 (Vertex and Fragment Shader)
public class FadeOutShader : MonoBehaviour
{
    Material material;
    float fadeDuration = 1f; // Duration of the fade effect in seconds

    // Start is called before the first frame update
    void Start()
    {
        material = GetComponent<Renderer>().material;
        if (material == null)
        {
            Debug.LogError("No material found on the game object.");
        }
    }

    public void StartFadeOut(float duration)
    {
        if (material != null)
        {
            fadeDuration = duration;
            material.shader = Shader.Find("Custom/Fade");
            Debug.Log("Starting fade out");
            StartCoroutine(FadeOut());
        }
        else
        {
            Debug.LogError("Cannot start fade out: No material found.");
        }
    }

    IEnumerator FadeOut()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            //            Debug.Log("Elapsed Time: " + elapsedTime / fadeDuration + " Alpha: " + alpha);
            material.SetFloat("_FadeAmount", alpha);
            yield return null; // Wait for the next frame
        }
        Debug.Log("Fade out complete");
        material.SetFloat("_FadeAmount", 0f); // Ensure it's fully faded out at the end
    }
}