using System;
using UnityEngine;

[Serializable]
public class PlantState
{
    [SerializeField] private float currentWater;
    [SerializeField] private float currentNutrients;

    //Vida
    [SerializeField] private float currentHealth = 100f;

    //Nivel de la planta
    [SerializeField] private float growthProgress = 1f;
}
