using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace RehabSim
{
    // Apunta tiempo y errores de cada intento en un CSV. No guarda datos del paciente
    public class RegistroPalancas : MonoBehaviour
    {
        private const string Cabecera = "fecha;dificultad;palancas;orden;segundos;errores;completada";

        [SerializeField] private PuzlePalancas puzle;
        [SerializeField] private string archivo = "sala_palancas.csv";

        private float inicio;
        private int errores;
        private string orden;
        private bool abierto;
        private bool conActividad;

        public string Ruta => Path.Combine(Application.persistentDataPath, archivo);

        private void OnEnable()
        {
            puzle.Preparado += Empezar;
            puzle.Acertada += AlAcertar;
            puzle.Fallada += AlFallar;
            puzle.Terminado += AlTerminar;
        }

        private void OnDisable()
        {
            puzle.Preparado -= Empezar;
            puzle.Acertada -= AlAcertar;
            puzle.Fallada -= AlFallar;
            puzle.Terminado -= AlTerminar;
            Cerrar(false);
        }

        private void Empezar()
        {
            Cerrar(false);
            inicio = Time.time;
            errores = 0;
            conActividad = false;
            abierto = true;
            orden = string.Join("-", puzle.Orden.Select(palanca => palanca.Identidad.nombre));
        }

        private void AlAcertar(Palanca palanca)
        {
            conActividad = true;
        }

        private void AlFallar(Palanca palanca)
        {
            conActividad = true;
            errores++;
        }

        private void AlTerminar()
        {
            Cerrar(true);
        }

        private void Cerrar(bool completada)
        {
            if (!abierto) return;
            abierto = false;
            if (!conActividad) return;

            string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string segundos = (Time.time - inicio).ToString("0.0", CultureInfo.InvariantCulture);
            string linea = string.Join(";", fecha, puzle.Dificultad.name, puzle.Orden.Count, orden,
                segundos, errores, completada ? "si" : "no");
            try
            {
                if (!File.Exists(Ruta)) File.WriteAllText(Ruta, Cabecera + Environment.NewLine);
                File.AppendAllText(Ruta, linea + Environment.NewLine);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // Por ejemplo, si el archivo está abierto en Excel
                Debug.LogWarning("No se pudo guardar el registro: " + error.Message, this);
            }
        }
    }
}
