using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destroy : MonoBehaviour
{
    void Start()
    {
        // Уничтожаем игровой объект, к которому прикреплён этот скрипт
        Destroy(gameObject);
    }
}