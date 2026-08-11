using Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio
{
    public abstract class Incidente : IComparable<Incidente>
    {
        private static int s_idAscendente = 0;
        private int _id;
        private DateTime _fecReporte;
        private Activo _activoAfectado;
        private string _descripcion;
        private Estado _estado;
        private int _impacto;
        private int _probabilidad;
        private int _severidad;
        public int Id
        {
            get { return this._id; }
        }
        public DateTime FecReporte
        {
            get { return this._fecReporte; }
            set { this._fecReporte = value; }
        }
        public Activo ActivoAfectado
        {
            get { return  this._activoAfectado; }
            set { this._activoAfectado = value; }
        }
        public string Descripcion
        {
            get { return this._descripcion; }
            set { this._descripcion = value; }
        }
        public Estado Estado
        {
            get { return this._estado; }
            set { this._estado = value; }
        }
        public int Impacto
        {
            get { return this._impacto; }
            set { this._impacto = value; }
        }
        public int Probabilidad
        {
            get { return this._probabilidad; }
            set { this._probabilidad = value; }
        }
        public int Severidad
        {
            get { return this._severidad; }
            set { this._severidad = value; }
        }
        public Incidente(DateTime fecReporte, Activo activoAfectado, string descripcion, Estado estado, int impacto, int probabilidad)
        {
            s_idAscendente++;
            this._id = s_idAscendente;
            this.FecReporte = fecReporte;
            this.ActivoAfectado = activoAfectado;
            this.Descripcion = descripcion;
            this.Estado = estado;
            this.Impacto = impacto;
            this.Probabilidad = probabilidad;           
        }
        public abstract override string ToString();
        public virtual int CalcularSeveridad()
        {
            int severidad = (this.Impacto * 12) + (this.Probabilidad * 8);
            if (this.ActivoAfectado.TieneBackup) 
            {
                severidad -= 15;
            }
            return severidad;
        }
        public int CompareTo(Incidente? other)
        {
            return this.Severidad.CompareTo(other.Severidad) * -1;
        }
    }
}
