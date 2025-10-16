using Microsoft.AspNetCore.Mvc;
using Prueba.Models;
using Prueba.Services;

namespace Prueba.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SolicitudCreditoController : ControllerBase
    {
        // Crear, consultar, actualizar y borrar 

        #region Instancias de los servicios necesarios para procesar las peticiones

        CrearSolicitudService crearSolicitud = new CrearSolicitudService();
        EliminaSolicitudService eliminaSolicitud = new EliminaSolicitudService();
        RecuperaSolicitudService recuperaSolicitud = new RecuperaSolicitudService();
        ActualizaSolicitudService actualizaSolicitud = new ActualizaSolicitudService();

        #endregion



        #region Controladores para crear nuevas solicitudes

        /// <summary>
        /// Método para crear una solicitud de crédito
        /// </summary>
        /// <returns>201 si la petición se creó exitosamente</returns>
        [HttpPost]
        public IActionResult CrearSolicitudDeCredito(TipoSolicitud tipoSolicitud)
        {
            if (tipoSolicitud.individual == null && tipoSolicitud.grupal == null)
                return BadRequest("La petición no puede ser vacía");

            if (tipoSolicitud.individual != null && tipoSolicitud.grupal == null)
                crearSolicitud.CrearSolicitudIndividual(tipoSolicitud);

            if(tipoSolicitud.individual == null && tipoSolicitud.grupal != null)
                crearSolicitud.CrearSolicitudGrupal(tipoSolicitud); 
                                       
            return Ok();
        }
   

        #endregion

        /// <summary>
        /// Recupera una solicitud de credito
        /// </summary>
        /// <returns>Objeto JSON con la información de la solicitud</returns>
        [HttpGet]
        public IActionResult RecuperarSolicitudDeCredito()
        {
            return Ok();
        }

        /// <summary>
        /// Actualiza la solicitud de crédito
        /// </summary>
        /// <returns>200 cuando la actualización se da de manera exitosa</returns>
        [HttpPut]
        public IActionResult ActualizarSolicitudDeCredito()
        {
            return Ok();
        }

        /// <summary>
        /// Elimina la petición de crédito de un usuario
        /// </summary>
        /// <returns>200 cuando el proceso se llevó a cabo de manera exitosa</returns>
        [HttpDelete]
        public IActionResult EliminaPeticionDeCredito()
        {
            return Ok();
        }

    }
}
