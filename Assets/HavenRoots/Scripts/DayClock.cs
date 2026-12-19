using UnityEngine;

public class DayClock : MonoBehaviour
{
    //Parametros de tiempo
    [SerializeField] private float dayDuration = 720f;
    [SerializeField] private float samplingInterval = 60f;

    //Controladores y calculadores del tiempo
    [SerializeField] private float elapseTime;
    [SerializeField] private Animator sunAnimator;

    [SerializeField] private int currentDay = 1;

    private float nextSampleTime;
    private float lastSampleTime;

 
    void Start()
    {
        if(sunAnimator == null){
           Debug.LogError("Se debe asignar el Animator del ciclo solar. ", this);
            enabled = false;
            return; 
        }
        Debug.Log("Inicio del ciclo del reloj");
        sunAnimator.speed = 0f;
        nextSampleTime = samplingInterval;
    }


    void Update()
    {
        if(dayDuration <= 0f){
            Debug.LogError("La duración del día debe ser mayor a cero. ", this);
            enabled = false;
            return;
        }

        float dayProgress = elapseTime / dayDuration;
        sunAnimator.Play ("Base Layer.SunCycle", 0 , dayProgress);

        //Controlamos los intervalos de obtención de muestras
        if(samplingInterval <=0f){
            Debug.LogError("El intervalo debe ser mayor a cero. ", this);
            enabled = false;
            return;
        }

        elapseTime += Time.deltaTime;
        
        ProcessCompletedDays();
        LogSamples(elapseTime);
        
        
    }

    private void ProcessCompletedDays(){
        while(elapseTime >= dayDuration){
            LogSamples(dayDuration);

            if (lastSampleTime < dayDuration){
                Debug.Log($"Día {currentDay}: lectura final en {dayDuration} s");
            }
            Debug.Log($"Fin del reloj del día {currentDay}.");

            elapseTime -= dayDuration;
            currentDay++;
            lastSampleTime = 0f;
            nextSampleTime = samplingInterval;
        }
    }

    private void LogSamples(float limit){
        while (nextSampleTime <= limit)
        {
            Debug.Log($"Día {currentDay}: lectura de parámetros en T:  {nextSampleTime} segundos");
            lastSampleTime = nextSampleTime;
            nextSampleTime += samplingInterval;
        }
    }
}
