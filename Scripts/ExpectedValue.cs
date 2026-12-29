using UnityEngine;

public class ExpectedValue : MonoBehaviour
{
    [Header("Numero de cartas")]
    [SerializeField] private int n_As = 4;
    [SerializeField] private int n_Tres = 4, n_Rey = 4, n_Caballo = 4, n_Sota = 4, n_Siete = 4, n_Seis = 4, n_Cinco = 4, n_Cuatro = 4, n_Dos = 4;

    [Header("Valores de cartas")]
    [SerializeField] private float v_As = 11;
    [SerializeField] private float v_Tres = 10, v_Rey = 4, v_Caballo = 3, v_Sota = 2, v_Siete = 0, v_Seis = 0, v_Cinco = 0, v_Cuatro = 0, v_Dos = 0;

    private float[] baraja;
    private float[] valorBaraja;
    private string[] nombreCarta;
    private int[] manoActual;
    private float cartasRestantes = 0;

    void Start()
    {
        Restart();

    }

    //Calcula la probabilidad del tipo de carta de la siguiente que salga si no se ha modificado la baraja
    public void CalcularProbabilidadesBase()
    {
        float probabilidad = 4f / 10f;
        probabilidad = (float)System.Math.Round(probabilidad, 2);

        float esperanza_As = probabilidad * v_As;
        esperanza_As = (float)System.Math.Round(esperanza_As, 2);

        float esperanza_Tres = probabilidad * v_Tres;
        esperanza_Tres = (float)System.Math.Round(esperanza_Tres, 2);

        float esperanza_Rey = probabilidad * v_Rey;
        esperanza_Rey = (float)System.Math.Round(esperanza_Rey, 2);

        float esperanza_Caballo = probabilidad * v_Caballo;
        esperanza_Caballo = (float)System.Math.Round(esperanza_Caballo, 2);

        float esperanza_Sota = probabilidad * v_Sota;
        esperanza_Sota = (float)System.Math.Round(esperanza_Sota, 2);

        float esperanza_Siete = probabilidad * v_Siete;
        esperanza_Siete = (float)System.Math.Round(esperanza_Siete, 2);

        float esperanza_Seis = probabilidad * v_Seis;
        esperanza_Seis = (float)System.Math.Round(esperanza_Seis, 2);

        float esperanza_Cinco = probabilidad * v_Cinco;
        esperanza_Cinco = (float)System.Math.Round(esperanza_Cinco, 2);

        float esperanza_Cuatro = probabilidad * v_Cuatro;
        esperanza_Cuatro = (float)System.Math.Round(esperanza_Cuatro, 2);

        float esperanza_Dos = probabilidad * v_Dos;
        esperanza_Dos = (float)System.Math.Round(esperanza_Dos, 2);

        Debug.Log("La probabilidad base de que salga cualquier carta es de " + probabilidad * 100f + "%");
        Debug.Log("La esperanza base de cada carta es la siguiente:\n As: " + esperanza_As + "\nTres: " + esperanza_Tres + "\nRey: " + esperanza_Rey + "\nCaballo: " +
            esperanza_Caballo + "\nSota: " + esperanza_Sota + "\nSiete: " + esperanza_Siete + "\nSeis: " + esperanza_Seis + "\nCinco: " + esperanza_Cinco + "\nCuatro: " +
            esperanza_Cuatro + "\nDos: " + esperanza_Dos);
    }

    //Comprueba la probabilidad y esperanza de la siguiente carta segun las cartas que quedan en la baraja
    public void CalcularProbabilidadesProximaCarta()
    {
        if (manoActual != null)
        {
            float[] probabilidades = new float[baraja.Length];
            float[] esperanzas = new float[baraja.Length];
            string mensaje = "";

            for (int i = 0; i < baraja.Length; i++)
            {
                probabilidades[i] = baraja[i] / cartasRestantes;
                probabilidades[i] = (float)System.Math.Round(probabilidades[i], 2);

                esperanzas[i] = probabilidades[i] * valorBaraja[i];
                esperanzas[i] = (float)System.Math.Round(esperanzas[i], 2);

                mensaje += "\nProbabilidad de " + nombreCarta[i] + ": " + probabilidades[i] * 100f + "%"
                    + "\nEsperanza de " + nombreCarta[i] + ": " + esperanzas[i];
            }

            Debug.Log(mensaje);
        }
        else
        {
            Debug.Log("La baraja esta completa, calculando las probabilidades base...");
            CalcularProbabilidadesBase();
        }
    }

    //Saca 3 cartas para la mano del jugador
    public void SacarMano()
    {
        if (!ComprobarBaraja())
        {
            Debug.Log("Baraja vacia. Volviendo a incluir las cartas en la baraja.");
            Restart();
            Debug.Log("Baraja rellenada.");
        }

        manoActual = new int[3];

        for (int i = 0; i < manoActual.Length; i++)
        {
            if (!ComprobarBaraja())
            {
                manoActual[i] = -1;
                if (i == manoActual.Length - 1)
                    Debug.Log("No quedan cartas");
            }
            else
            {
                int nuevaCarta = Random.Range(0, baraja.Length);

                while (baraja[nuevaCarta] == 0)
                {
                    nuevaCarta = Random.Range(0, baraja.Length);
                }

                manoActual[i] = nuevaCarta;
                baraja[nuevaCarta] -= 1;
                cartasRestantes -= 1;
            }
        }

        MostrarMano();
    }

    // Vuelve a incluir todas las cartas en la baraja
    public void Restart()
    {
        n_As = 4;
        n_Tres = 4;
        n_Rey = 4;
        n_Caballo = 4;
        n_Sota = 4;
        n_Siete = 4;
        n_Seis = 4;
        n_Cinco = 4;
        n_Cuatro = 4;
        n_Dos = 4;

        baraja = new float[] { n_As, n_Tres, n_Rey, n_Caballo, n_Sota, n_Siete, n_Seis, n_Cinco, n_Cuatro, n_Dos };
        valorBaraja = new float[] { v_As, v_Tres, v_Rey, v_Caballo, v_Sota, v_Siete, v_Seis, v_Cinco, v_Cuatro, v_Dos };
        nombreCarta = new string[] { "As", "Tres", "Rey", "Caballo", "Sota", "Siete", "Seis", "Cinco", "Cuatro", "Dos" };
        manoActual = null;
        for (int i = 0; i < baraja.Length; i++)
        {
            cartasRestantes += baraja[i];
        }

        Debug.Log("Se han añadido de nuevo todas las cartas a la baraja.");
    }

    //Muestra las cartas en la mano del jugador
    public void MostrarMano()
    {
        if (manoActual != null)
        {
            string cartasMano = "";

            for (int i = 0; i < manoActual.Length; i++)
            {
                if (manoActual[i] >= 0)
                    cartasMano += nombreCarta[manoActual[i]] + "\n";
            }
            Debug.Log("La mano actual es:\n" + cartasMano);
        }
        else
        {
            Debug.Log("La mano esta vacia.");
        }
    }

    //Muestra cuantas cartas hay de cada en la baraja, usado sobretodo para comprobar el resto de funciones.
    public void MostrarBaraja()
    {
        string cartasBaraja = "";

        for (int i = 0; i < baraja.Length; i++)
        {
            cartasBaraja += nombreCarta[i] + " -> " + baraja[i] + "\n";
        }
        Debug.Log("La baraja actual contiene " + cartasRestantes + " cartas:\n" + cartasBaraja);
    }

    //Comprueba que la baraja no este vacia
    private bool ComprobarBaraja()
    {
        for (int i = 0; i < baraja.Length; i++)
        {
            if (baraja[i] != 0)
                return true;
        }
        return false;
    }
}