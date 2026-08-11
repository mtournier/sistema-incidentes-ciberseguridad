using Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio
{
    public class Ramsomware : Incidente
    {
        private bool _tieneDatosEncriptados;
        private bool _tieneExfiltracion;
        public bool TieneDatosEncriptados
        {
            get { return this._tieneDatosEncriptados; }
            set { this._tieneDatosEncriptados = value; }
        }
        public bool TieneExfiltracion
        {
            get { return this._tieneExfiltracion; }
            set { this._tieneExfiltracion = value; }
        }
        public Ramsomware(DateTime fecReporte, Activo activoAfectado, string descripcion, Estado estado, 
            int impacto, int probabilidad, bool tieneDatosEncriptados, bool tieneExfiltracion) : 
            base(fecReporte, activoAfectado, descripcion, estado, impacto, probabilidad)
        {
            this.TieneDatosEncriptados = tieneDatosEncriptados;
            this.TieneExfiltracion = tieneExfiltracion;
        }
        public override string ToString()
        {
            return "Ramsomware - Id: " + this.Id + " | Fecha reporte: " + this.FecReporte +
                   " | Datos Encriptados: " + this.TieneDatosEncriptados + " | Exfiltracion: " + this.TieneExfiltracion + " | Estado: " + this.Estado + "\n Calculo de Severidad: " + this.CalcularSeveridad();
        }
        public override int CalcularSeveridad()
        {
            int severidad = base.CalcularSeveridad();
            if (this.TieneDatosEncriptados) severidad += 20;
            if (this.TieneExfiltracion) severidad += 25;
            if (severidad > 100) severidad = 100;
            return severidad;
        }
    }
}
