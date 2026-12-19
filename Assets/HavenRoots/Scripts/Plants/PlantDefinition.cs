using UnityEngine;

[CreateAssetMenu(fileName = "PlantDefinition", menuName = "Scriptable Objects/PlantDefinition")]
public class PlantDefinition : ScriptableObject
{
    [Header("Datos generales:")]
    [SerializeField] private string plantName;
    [SerializeField] private string description;
    [SerializeField] private int price;

    [Header("Consumos y límites:")]
    [Header("Agua:")]
    [SerializeField] private float dailyWaterRequirement;
    [SerializeField] private float maximumWaterLimit;
    [SerializeField] private float minimumWaterLimit; 

    [Header("Nutirentes:")]
    [SerializeField] private float dailyNutrientRequirement;
    [SerializeField] private float maximumNutrientsLimit;
    [SerializeField] private float minimumNutrientsLimit; 

    [Header("Luz:")]
    [SerializeField] private float dailyLightRequirement;
    [SerializeField] private float maximumLightLimit;
    [SerializeField] private float minimumLightLimit; 

    [Header("Temperatura:")]
    [SerializeField] private float minimumTemperatureLimit;
    [SerializeField] private float maximumTemperatureLimit;

    [Header("Humedad:")]
    [SerializeField] private float minimumHumidityLimit; 
    [SerializeField] private float maximumHumidityLimit; 

//TODO: es la función que calcula el porcentaje diario efectivo de crecimiento que se va a aplicar...
    [Header("Valores modicadores de las instancias:")]
    [SerializeField] private float baseGrowthPorcentage; 
    [SerializeField] private float rewardProgressThreehold; 

    
    
}
