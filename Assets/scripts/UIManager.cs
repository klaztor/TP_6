using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class UIManager : MonoBehaviour
{

    public TMP_InputField IngresoMensaje;
    public TextMeshProUGUI txtMensaje;
    public int numeroIngresado;
    public TMP_InputField input_IngresoNumero;
    public TextMeshProUGUI txtCuadradoNumIngresado;

    // Start is called before the first frame update
    void Start()
    {
        txtMensaje.gameObject.SetActive(false);
    }

    public void ShowMessage(){
            txtMensaje.text = IngresoMensaje.text;
            txtMensaje.gameObject.SetActive(true);
            numeroIngresado = int.Parse(input_IngresoNumero.text);
            txtCuadradoNumIngresado.text = (numeroIngresado * numeroIngresado).ToString();
    }


}
