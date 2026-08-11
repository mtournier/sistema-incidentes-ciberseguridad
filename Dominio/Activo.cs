using Dominio.Enums;
using Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dominio
{
    public class Activo : IValidable, IComparable<Activo>
    {
        private static int s_idAscendente = 0;
        private string _id;
        private string _nombre;
        private TipoActivo _tipoActivo;
        private int _criticidad;
        private bool _tieneBackup;
        public string Id
        {
            get {  return this._id; }
        }
        public string Nombre
        {
            get { return this._nombre; }
            set { this._nombre = value; }
        }
        public TipoActivo TipoActivo
        {
            get { return this._tipoActivo; }
            set {  this._tipoActivo = value; }
        }
        public int Criticidad
        {
            get { return this._criticidad; }
            set { this._criticidad = value; }
        }
        public bool TieneBackup
        {
            get { return this._tieneBackup; }
            set { this._tieneBackup = value; }
        }
        public Activo(string nombre, TipoActivo tipoActivo, int criticidad, bool tieneBackup)
        {
            this.TipoActivo = tipoActivo;
            this._id = GenerarId();
            this.Nombre = nombre;
            this.Criticidad = criticidad;
            this.TieneBackup = tieneBackup;
        }

        private string GenerarId()
        {
            s_idAscendente++;
            return this.TipoActivo.ToString() + s_idAscendente.ToString("D4");
        }
        public override bool Equals(object? obj)
        {
            if(obj == null || !(obj is Activo)) return false;
            Activo otro = obj as Activo;
            return this._id.Equals(otro._id);
        }
        public override string ToString()
        {
            return "id: " + this.Id + " ; nombre: " + this.Nombre + " ; tipo activo: " + this.TipoActivo + " ; criticidad: " + this.Criticidad + " ; tiene backup: " + this.TieneBackup;
        }

        public void Validar()
        {
            
        }

        public int CompareTo(Activo? other)
        {
            return this.Id.CompareTo(other.Id);
        }
    }
}