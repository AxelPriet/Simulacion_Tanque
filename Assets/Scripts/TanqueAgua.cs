using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TanqueAgua : MonoBehaviour
{
    public int AguaInicial = 0;
    public int AguaMaxima = 500;
    public int AguaEntra = 30;
    public int AguaSale = 20;
    public int AguaActual;
    public int minuto;

    private float timer = 0;
    private int iteration = 0;
    private float secondsPerIteration = 1f;

  
    public Transform waterVisual;   
    public float tankHeight = 10;   
    private Vector3 initialPos;     

    void Start()
    {
        AguaActual = AguaInicial;

        if (waterVisual != null)
            initialPos = waterVisual.localPosition;

        DrawWater(); 
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= secondsPerIteration)
        {
            timer = 0;
            Simulate();
        }
    }

    void Simulate()
    {

        if (AguaActual == AguaMaxima) return;
        minuto++;
        iteration++;
        AguaActual = AguaActual + AguaEntra - AguaSale;
        Debug.Log("Iteracion" + iteration + ": El tanque pasado " + minuto + " minuto tiene " + AguaActual + " litros de agua");

        DrawWater(); 
    }

    void DrawWater()
    {
        if (waterVisual == null) return;

        
        float fillPercent = (float)AguaActual / AguaMaxima;

        
        Vector3 scale = waterVisual.localScale;
        scale.y = fillPercent * tankHeight;
        waterVisual.localScale = scale;

        
        Vector3 pos = waterVisual.localPosition;
        pos.y = (scale.y / 2f) + initialPos.y;
        waterVisual.localPosition = pos;
    }
}
