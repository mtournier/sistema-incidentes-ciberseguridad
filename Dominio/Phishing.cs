using Dominio.Enums;

namespace Dominio
{
    public class Phishing : Incidente
    {
        private string _canalUsado;
        private bool _entregoCredenciales;
        private bool _haTransferidoDatos;
        public string CanalUsado
        {
            get { return this._canalUsado; }
            set { this._canalUsado = value; }
        }
        public bool EntregoCredenciales
        {
            get { return this._entregoCredenciales; }
            set { this._entregoCredenciales = value; }
        }
        public bool HaTransferidoDatos
        {
            get { return this._haTransferidoDatos; }
            set { this._haTransferidoDatos = value; }
        }
        public Phishing(DateTime fecReporte, Activo activoAfectado, string descripcion, Estado estado, 
            int impacto, int probabilidad, string canalUsado, bool entregoCredenciales, bool haTransferidoDatos) : 
            base(fecReporte,activoAfectado,descripcion,estado,impacto,probabilidad)
        {
            this.CanalUsado = canalUsado;
            this.EntregoCredenciales = entregoCredenciales;
            this.HaTransferidoDatos = haTransferidoDatos;
        }
        public override string ToString()
        {
            return "Phishing - Id: " + this.Id + " | Fecha reporte: " + this.FecReporte +
                   " | Canal: " + this.CanalUsado + " | Estado: " + this.Estado + "\n Calculo de Severidad: " + this.CalcularSeveridad();
        }
    }
}
