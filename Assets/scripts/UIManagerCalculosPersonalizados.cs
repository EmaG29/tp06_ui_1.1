using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManagerCalculosPersonalizados : MonoBehaviour
{
    public TMP_InputField input_Numero1;
    public TMP_InputField input_Numero2;
    public TextMeshProUGUI txt_RtaSuma;
    public TextMeshProUGUI txt_RtaResta;
    public TextMeshProUGUI txt_RtaMultiplicacion;
    public TextMeshProUGUI txt_RtaDivision;
    float num1;
    float num2;

    // Start is called before the first frame update
    void Start()
    {
        txt_RtaSuma.gameObject.SetActive(false);
        txt_RtaResta.gameObject.SetActive(false);
        txt_RtaMultiplicacion.gameObject.SetActive(false);
        txt_RtaDivision.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ShowResults(){
        num1= float.Parse(input_Numero1.text);
        num2= float.Parse(input_Numero2.text);
        txt_RtaSuma.gameObject.SetActive(true);
        txt_RtaResta.gameObject.SetActive(true);
        txt_RtaMultiplicacion.gameObject.SetActive(true);
        txt_RtaDivision.gameObject.SetActive(true);
        
        txt_RtaSuma.text = "El resultado de la suma entre " + num1 + " y " + num2 + " es: " + (num1+num2).ToString();
        txt_RtaResta.text = "El resultado de la resta entre " + num1 + " y " + num2 + " es: " + (num1-num2).ToString();
        txt_RtaMultiplicacion.text = "El resultado de la multiplicación entre " + num1 + " y " + num2 + " es: " + (num1*num2).ToString();
        txt_RtaDivision.text = "El resultado de la división entre " + num1 + " y " + num2 + " es: " + (num1/num2).ToString();
        

        


       
    }
}
