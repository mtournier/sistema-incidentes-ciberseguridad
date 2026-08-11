using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio
{
    public class Cuenta
    {
        private static int s_idAscendente = 0;
        private int _id;
        private string _titular;
        private bool _tieneMFA;
        private DateTime _fecLastPass;
        private List<Activo> _activos;

        public int Id
        {
            get { return this._id; }
        }
        public string Titular
        {
            get { return this._titular; }
            set { this._titular = value; }
        }
        public bool TieneMFA
        {
            get { return this._tieneMFA; }
            set { this._tieneMFA = value; }
        }
        public DateTime FecLastPass
        {
            get { return this._fecLastPass; }
            set { this._fecLastPass = value; }
        }
        public List<Activo> Activos
        {
            get { return new List<Activo>(this._activos); }
        }
        public Cuenta(string titular, bool tieneMFA, DateTime fecLastPass, List<Activo> activos)
        {
            s_idAscendente++;
            this._id = s_idAscendente;
            this.Titular = titular;
            this.TieneMFA = tieneMFA;
            this.FecLastPass = fecLastPass;
            this._activos = activos;
        }
        public void AgregarActivosALista(List<Activo> aAgregar)
        {
            foreach(Activo unActivo in this._activos)
            {
                aAgregar.Add(unActivo);
            }
        }

        // Nuevo metodo para desasociar un activo de la cuenta
        public void DesasociarActivo(string idActivo)
        {
            Activo aEliminar = null;
            foreach (Activo unActivo in this._activos)
            {
                if (unActivo.Id == idActivo)
                {
                    aEliminar = unActivo;
                    break;
                }
            }
            if (aEliminar != null)
            {
                this._activos.Remove(aEliminar);
            }
        }
    }
}
