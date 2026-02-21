using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Draw : MonoBehaviour
{
      //Public: Variables de entrada
      public InputActionReference drawInput;
      public  Transform drawPositionSource;
      public float lineWidth = 0.03f;
      public Material lineMaterial;
      public float distanceThreshold = 0.05f;

      //Private: elementos helpers
      private List<Vector3> currentLinePositions = new List<Vector3>();
      private XRController controller;
      private bool isDrawing = false;
      private LineRenderer currentLine;


    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<XRController>();
    }

    // Update is called once per frame
    void Update()
    {
        // Obtener el valor del trigger para verificar si esta dibujando
        float triggerValue = drawInput.action.ReadValue<float>();
        bool isPressed = triggerValue > 0.1f;

    // Si no esta dibujando y presiono el boton 
        if (!isDrawing &&  isPressed)
        {

        }

    }

    void StartDrawing()
    {
        // pasar la variable a verdadero 
        isDrawing = true;

        // crear una linea
        // generar un objeto tipo gameobjet
        GameObject lineGameObject = new GameObject("Line");
        currentLine = lineGameObject.AddComponent<LineRenderer>();


        //forzar las coordenadad globales para que las guardemos 
    currentLine.useWorldSpace = true;


        // configurar el grosor de la linea 
        currentLine.startWidth = lineWidth;
        currentLine.endWidth = lineWidth;



        // actualizar la linea 
        UpdateLine();
    }


 

    void UpdateLine()
    {
    currentLinePositions.Add ( drawPositionSource.position);
    currentLine.positionCount = currentLinePositions.Count;
    currentLine.SetPositions ( currentLinePositions.ToArray());


    currentLine.material = lineMaterial;
    currentLine.startWidth = lineWidth;

    }


    void StopDrawing()
    {
    isDrawing = false;
    currentLinePositions.Clear();
    currentLine = null;

    }



    void UpdateDrawing()
    {
        // check if we have a line 
        if (!currentLine || currentLinePositions.Count==0)
        return;

        Vector3 lastSetPositions = currentLinePositions [currentLinePositions.Count - 1 ];
        if (Vector3.Distance(lastSetPositions,drawPositionSource.position) > distanceThreshold )
        {

        }

    }  

}





