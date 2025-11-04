using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using extOSC;

public class PlayerOSC : MonoBehaviour
{
    public extOSC.OSCReceiver oscReceiver;

    public static float Proportion(float value, float inputMin, float inputMax, float outputMin, float outputMax)
    {
        return Mathf.Clamp(((value - inputMin) / (inputMax - inputMin) * (outputMax - outputMin) + outputMin), outputMin, outputMax);
    }

    void TraiterOscTOF(OSCMessage message)
    {
        // Si le message n'a pas d'argument ou l'argument n'est pas un Int on l'ignore
        if (message.Values.Count == 0)
        {
            Debug.Log("No value in OSC message");
            return;
        }

        if (message.Values[0].Type != OSCValueType.Int)
        {
            Debug.Log("Value in message is not an Int");
            return;
        }

        // Récupérer la valeur de l’angle depuis le message OSC
        int value = message.Values[0].IntValue;

        // EXEMPLE : utiliser la valeur pour appliquer une rotation
        // Adapter proportionnellement la valeur reçue
        float position = Proportion(value, 0, 4095, -1, 1);
        // Appliquer la rotation à l’objet
        transform.position = new Vector3(transform.position.x, position, transform.position.z);
    }

    void Start()
    {
        oscReceiver.Bind("/TOF", TraiterOscTOF);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
