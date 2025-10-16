using Prueba.Models;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Prueba.Services
{
    public class CrearSolicitudService
    {

        #region Métodos para crear solicitudes

        /// <summary>
        /// crea una solicitud individual
        /// </summary>
        /// <param name="solicitudIndividual">Objeto TipoSolicitud</param>
        /// <returns>true cuanddo la solicitud individual se generea exitosamente, retorna false cuando ha ocurrido un error durante el proceso de creación de la solicitud</returns>
        public bool CrearSolicitudIndividual(TipoSolicitud solicitudIndividual)
        {
            
            try
            {
                if (!ValidaCamposSolicitud(solicitudIndividual))
                    throw new Exception();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        /// <summary>
        /// crea una solicitud grupal
        /// </summary>
        /// <param name="solicitudGrupal">Lista con objetos de tipo TipoSolicitud</param>
        /// <returns>true cuanddo la solicitud grupal se generea exitosamente, retorna false cuando ha ocurrido un error durante el proceso de creación de la solicitud</returns>
        public bool CrearSolicitudGrupal(TipoSolicitud solicitudGrupal)
        {
            try
            {

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        #endregion


        #region Métodos para validar datos 

        /// <summary>
        /// Valida si el nombre ingresado se ha ingredo contine caractéres válidos
        /// </summary>
        /// <param name="nombre">cadena con el nombre del solicitante</param>
        /// <returns>true si el nombre es válido, false cuando el nombre no es válido</returns>
        public bool ValidaNombre(string nombre)
        {
            string patron = "^[a-zA-Z´]$";

            var validacionExitosa = Regex.Match(nombre, patron);

            if (validacionExitosa.Success && !string.IsNullOrEmpty(nombre))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        /// <summary>
        /// Valida si el rfc ingresado contiene caracteres válidos y cuenta con la longitud adecuada
        /// </summary>
        /// <param name="rfc"></param>
        /// <returns>si el rfc es válido, false cuando el rfc es inválido</returns>
        public bool ValidaRfc(string rfc)
        {
            
            string patron = "^[a-zA-Z]{13}$";

            var validacionExitosa = Regex.Match(rfc, patron);

            if (validacionExitosa.Success && !string.IsNullOrEmpty(rfc))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Valida si el CURP contiene caracteres válidos y cuenta con la longitud adecuada
        /// </summary>
        /// <returns></returns>
        public bool ValidaCurp(string curp)
        {            
            string patron = "^[a-zA-Z0-9]{18}$";

            var validacionExitosa = Regex.Match(curp, patron);

            if (validacionExitosa.Success && !string.IsNullOrEmpty(curp))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        
        /// <summary>
        /// Valida si el domicilio contine caracteres válidos, se define una longitud máxima de 100 caracteres para el guardado de la información 
        /// </summary>
        /// <returns>true si el domicilio es válido, false cuando el domicilio es inválido</returns>
        public bool ValidaDomicilio(string domicilio)
        {
            string patron = "^[a-zA-Z´0-9]{100}$";

            var validacionExitosa = Regex.Match(domicilio, patron);

            if (validacionExitosa.Success && !string.IsNullOrEmpty(domicilio))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Valida que el ingreso mensual solo contenga números
        /// </summary>
        /// <returns> true cuando el ingreso solo contiene números, false cuando el número es inválido</returns>
        public bool ValidaIngresoMensual(string ingresoMesual)
        {
            string patron = "^[0-9]$";

            var validacionExitosa = Regex.Match(ingresoMesual, patron);

            if (validacionExitosa.Success && !string.IsNullOrEmpty(ingresoMesual))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Evalua los campos de la solictud 
        /// </summary>
        /// <param name="solicitudIndividual"></param>
        /// <returns> true cuando todos los campos son válidos</returns>
        /// <exception cref="Exception">excepción cuando alguno de los campos no es válido</exception>
        public bool ValidaCamposSolicitud(TipoSolicitud solicitudIndividual)
        {
         
            var solicitud = solicitudIndividual.individual;
            

            if (!ValidaNombre(solicitud.nombre))
                throw new Exception("El nombre contiene caractéres inválidos o se encuentra vacío");

            if (!ValidaRfc(solicitud.rfc))
                throw new Exception("El rfc contiene caractéres inválidos o se encuentra vacío");

            if (!ValidaCurp(solicitud.curp))
                throw new Exception("El curp contiene caractéres inválidos o se encuentra vacío");

            if (!ValidaDomicilio(solicitud.domicilio))
                throw new Exception("El domicilio caractéres inválidos o se encuentra vacío");

            if (!ValidaIngresoMensual(solicitud.nombre))
                throw new Exception("El nombre contiene caractéres inválidos o se encuentra vacío");

            if (ValidaNombre(solicitud.nombre) && ValidaRfc(solicitud.rfc) && ValidaCurp(solicitud.curp)
                && ValidaDomicilio(solicitud.domicilio) && ValidaIngresoMensual(solicitud.nombre))
                return true;
            
            return false;
        }


        /// <summary>
        /// Vaslida que la longitud de la lista sea de 3 peticiones
        /// </summary>
        /// <param name="solicitudGrupal"> lista de tipo Tipo Solicitud</param>
        /// <returns>true cuando la solicitud cumple con la longitud adecuada, falso cuando la solicitud excede los 3 elementos</returns>
        public bool ValidarLogitudSolicitudGrupal(TipoSolicitud solicitudGrupal)
        {
            bool longitudListaSolicitudes = false;
            int longitudPermitida = 3;

            if (solicitudGrupal.Count() > longitudPermitida)
            {
                longitudListaSolicitudes = false;
            }
            else
            {
                longitudListaSolicitudes = true;
            }
            return longitudListaSolicitudes;
        }

        #endregion
    }
}
